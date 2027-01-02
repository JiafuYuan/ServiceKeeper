using Yi.Abp.Domain.Entities;
using Yi.Abp.Domain.Shared.Enums;

namespace Yi.Abp.Domain.Managers
{
    /// <summary>
    /// NSSM 环境探测结果
    /// </summary>
    public class NssmDetectResult
    {
        public bool IsAvailable { get; set; }

        public string? ResolvedPath { get; set; }

        public string? Version { get; set; }

        /// <summary>
        /// 探测来源：Configured / AppTools / AppNssm / RepoFallback / SystemPath / NotFound
        /// </summary>
        public string Source { get; set; } = "NotFound";

        public string Message { get; set; } = string.Empty;
    }

    /// <summary>
    /// NSSM 命令执行结果
    /// </summary>
    public class NssmCommandResult
    {
        public bool IsSuccess { get; set; }

        public int ExitCode { get; set; }

        /// <summary>
        /// 仅用于日志与界面展示的命令预览（实际执行严格使用 ProcessStartInfo.ArgumentList）
        /// </summary>
        public string CommandDisplay { get; set; } = string.Empty;

        public string StandardOutput { get; set; } = string.Empty;

        public string StandardError { get; set; } = string.Empty;

        public string ErrorMessage { get; set; } = string.Empty;
    }

    /// <summary>
    /// NSSM 服务状态查询结果
    /// </summary>
    public class NssmStatusResult
    {
        public ServiceStatusEnum Status { get; set; } = ServiceStatusEnum.Unknown;

        public int ExitCode { get; set; }

        public string RawOutput { get; set; } = string.Empty;

        public string RawError { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;
    }

    /// <summary>
    /// NSSM 命令行执行器抽象（所有 Windows Service 操作均通过此接口隔离，便于单测 Mock）
    /// </summary>
    public interface INssmExecutor
    {
        Task<NssmDetectResult> DetectNssmAsync(CancellationToken cancellationToken = default);

        Task<NssmCommandResult> InstallAsync(ManagedServiceEntity service, CancellationToken cancellationToken = default);

        Task<NssmCommandResult> ApplyRuntimeConfigAsync(ManagedServiceEntity service, CancellationToken cancellationToken = default);

        Task<NssmCommandResult> StartAsync(string serviceName, CancellationToken cancellationToken = default);

        Task<NssmCommandResult> StopAsync(string serviceName, CancellationToken cancellationToken = default);

        Task<NssmCommandResult> RestartAsync(string serviceName, CancellationToken cancellationToken = default);

        Task<NssmCommandResult> RemoveAsync(string serviceName, CancellationToken cancellationToken = default);

        Task<NssmStatusResult> GetStatusAsync(string serviceName, CancellationToken cancellationToken = default);
    }
}
