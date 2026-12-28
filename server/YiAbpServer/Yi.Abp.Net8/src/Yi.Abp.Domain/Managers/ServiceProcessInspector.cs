using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.Extensions.Logging;
using Volo.Abp.DependencyInjection;
using Yi.Abp.Domain.Shared.Enums;

namespace Yi.Abp.Domain.Managers
{
    /// <summary>
    /// Windows SCM 只读进程探针结果
    /// </summary>
    public class ServiceProcessSnapshot
    {
        public bool IsFound { get; set; }

        public bool IsAccessDenied { get; set; }

        public ServiceStatusEnum? ScmStatus { get; set; }

        public int? Pid { get; set; }

        public bool IsProcessAlive { get; set; }

        public DateTime? ProcessStartTime { get; set; }

        public double? WorkingSetMb { get; set; }

        public string? ErrorMessage { get; set; }
    }

    /// <summary>
    /// 服务进程只读探针抽象（便于单元测试与跨平台隔离）
    /// </summary>
    public interface IServiceProcessInspector
    {
        ServiceProcessSnapshot Inspect(string serviceName);
    }

    /// <summary>
    /// 基于 Windows SCM 只读 API（OpenSCManager / OpenService / QueryServiceStatusEx）的服务进程探针。
    /// 零写入权限需求；权限不足或服务不存在时优雅降级，不抛出未处理异常。
    /// </summary>
    public class WindowsServiceProcessInspector : IServiceProcessInspector, ISingletonDependency
    {
        private const uint ScManagerConnect = 0x0001;
        private const uint ServiceQueryStatus = 0x0004;
        private const int ScStatusProcessInfo = 0;

        private const int ErrorAccessDenied = 5;
        private const int ErrorServiceDoesNotExist = 1060;

        private const uint ServiceStopped = 0x00000001;
        private const uint ServiceStartPending = 0x00000002;
        private const uint ServiceStopPending = 0x00000003;
        private const uint ServiceRunning = 0x00000004;
        private const uint ServiceContinuePending = 0x00000005;
        private const uint ServicePausePending = 0x00000006;
        private const uint ServicePaused = 0x00000007;

        private readonly ILogger<WindowsServiceProcessInspector> _logger;

        public WindowsServiceProcessInspector(ILogger<WindowsServiceProcessInspector> logger)
        {
            _logger = logger;
        }

        public ServiceProcessSnapshot Inspect(string serviceName)
        {
            if (string.IsNullOrWhiteSpace(serviceName) || !OperatingSystem.IsWindows())
            {
                return new ServiceProcessSnapshot();
            }

            IntPtr scManager = IntPtr.Zero;
            IntPtr serviceHandle = IntPtr.Zero;

            try
            {
                scManager = OpenSCManagerW(null, null, ScManagerConnect);
                if (scManager == IntPtr.Zero)
                {
                    var err = Marshal.GetLastWin32Error();
                    return BuildWin32FailureSnapshot(err, "OpenSCManager");
                }

                serviceHandle = OpenServiceW(scManager, serviceName.Trim(), ServiceQueryStatus);
                if (serviceHandle == IntPtr.Zero)
                {
                    var err = Marshal.GetLastWin32Error();
                    return BuildWin32FailureSnapshot(err, "OpenService");
                }

                var structSize = Marshal.SizeOf<ServiceStatusProcess>();
                var buffer = Marshal.AllocHGlobal(structSize);
                try
                {
                    if (!QueryServiceStatusEx(
                        serviceHandle,
                        ScStatusProcessInfo,
                        buffer,
                        (uint)structSize,
                        out _))
                    {
                        var err = Marshal.GetLastWin32Error();
                        return BuildWin32FailureSnapshot(err, "QueryServiceStatusEx");
                    }

                    var statusProcess = Marshal.PtrToStructure<ServiceStatusProcess>(buffer);
                    var scmStatus = MapScmState(statusProcess.dwCurrentState);
                    var pid = statusProcess.dwProcessId > 0 ? (int?)statusProcess.dwProcessId : null;

                    var snapshot = new ServiceProcessSnapshot
                    {
                        IsFound = true,
                        ScmStatus = scmStatus,
                        Pid = pid
                    };

                    if (pid.HasValue)
                    {
                        EnrichProcessMetrics(snapshot, pid.Value);
                    }

                    return snapshot;
                }
                finally
                {
                    Marshal.FreeHGlobal(buffer);
                }
            }
            catch (Exception ex)
            {
                _logger.LogDebug(ex, "只读探测 Windows 服务进程失败：{ServiceName}", serviceName);
                return new ServiceProcessSnapshot
                {
                    ErrorMessage = ex.Message
                };
            }
            finally
            {
                if (serviceHandle != IntPtr.Zero)
                {
                    CloseServiceHandle(serviceHandle);
                }

                if (scManager != IntPtr.Zero)
                {
                    CloseServiceHandle(scManager);
                }
            }
        }

        private static void EnrichProcessMetrics(ServiceProcessSnapshot snapshot, int pid)
        {
            Process process;
            try
            {
                process = Process.GetProcessById(pid);
            }
            catch (ArgumentException)
            {
                snapshot.IsProcessAlive = false;
                return;
            }
            catch (InvalidOperationException)
            {
                snapshot.IsProcessAlive = false;
                return;
            }
            catch (Win32Exception)
            {
                snapshot.IsProcessAlive = snapshot.ScmStatus == ServiceStatusEnum.Running;
                return;
            }

            using (process)
            {
                EnrichProcessMetricsCore(
                    snapshot,
                    () => process.HasExited,
                    () => process.WorkingSet64,
                    () => process.StartTime);
            }
        }

        internal static void EnrichProcessMetricsCore(
            ServiceProcessSnapshot snapshot,
            Func<bool> getHasExited,
            Func<long> getWorkingSet64,
            Func<DateTime> getStartTime)
        {
            try
            {
                snapshot.IsProcessAlive = !getHasExited();
            }
            catch (Win32Exception)
            {
                // 非管理员探测高权限进程 HasExited 可能被拒：若 SCM 报告为 Running 且有 PID，按存活降级处理
                snapshot.IsProcessAlive = snapshot.ScmStatus == ServiceStatusEnum.Running;
            }
            catch (InvalidOperationException)
            {
                snapshot.IsProcessAlive = false;
            }
            catch (NotSupportedException)
            {
                snapshot.IsProcessAlive = snapshot.ScmStatus == ServiceStatusEnum.Running;
            }
            catch
            {
                snapshot.IsProcessAlive = snapshot.ScmStatus == ServiceStatusEnum.Running;
            }

            try
            {
                snapshot.WorkingSetMb = Math.Round(getWorkingSet64() / (1024.0 * 1024.0), 2);
            }
            catch
            {
                // 无权读取内存或进程瞬时退出，优雅降级
            }

            try
            {
                snapshot.ProcessStartTime = getStartTime();
            }
            catch
            {
                // 非管理员查询高权限进程 StartTime 可能触发 Win32Exception，静默降级
            }
        }

        private static ServiceProcessSnapshot BuildWin32FailureSnapshot(int win32Error, string apiName)
        {
            if (win32Error == ErrorServiceDoesNotExist)
            {
                return new ServiceProcessSnapshot
                {
                    IsFound = false,
                    ScmStatus = ServiceStatusEnum.NotInstalled
                };
            }

            if (win32Error == ErrorAccessDenied)
            {
                return new ServiceProcessSnapshot
                {
                    IsFound = false,
                    IsAccessDenied = true,
                    ErrorMessage = $"{apiName} 权限不足（Win32 Error 5）"
                };
            }

            return new ServiceProcessSnapshot
            {
                IsFound = false,
                ErrorMessage = $"{apiName} 失败（Win32 Error {win32Error}）"
            };
        }

        private static ServiceStatusEnum MapScmState(uint dwCurrentState)
        {
            return dwCurrentState switch
            {
                ServiceStopped => ServiceStatusEnum.Stopped,
                ServiceStartPending => ServiceStatusEnum.Starting,
                ServiceStopPending => ServiceStatusEnum.Stopping,
                ServiceRunning => ServiceStatusEnum.Running,
                ServiceContinuePending => ServiceStatusEnum.Paused,
                ServicePausePending => ServiceStatusEnum.Paused,
                ServicePaused => ServiceStatusEnum.Paused,
                _ => ServiceStatusEnum.Unknown
            };
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct ServiceStatusProcess
        {
            public uint dwServiceType;
            public uint dwCurrentState;
            public uint dwControlsAccepted;
            public uint dwWin32ExitCode;
            public uint dwServiceSpecificExitCode;
            public uint dwCheckPoint;
            public uint dwWaitHint;
            public uint dwProcessId;
            public uint dwServiceFlags;
        }

        [DllImport("advapi32.dll", EntryPoint = "OpenSCManagerW", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr OpenSCManagerW(string? machineName, string? databaseName, uint dwAccess);

        [DllImport("advapi32.dll", EntryPoint = "OpenServiceW", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr OpenServiceW(IntPtr hSCManager, string lpServiceName, uint dwDesiredAccess);

        [DllImport("advapi32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool QueryServiceStatusEx(
            IntPtr hService,
            int infoLevel,
            IntPtr lpBuffer,
            uint cbBufSize,
            out uint pcbBytesNeeded);

        [DllImport("advapi32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool CloseServiceHandle(IntPtr hSCObject);
    }
}
