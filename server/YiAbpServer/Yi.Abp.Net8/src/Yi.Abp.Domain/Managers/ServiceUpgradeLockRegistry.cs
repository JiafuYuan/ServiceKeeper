using System.Collections.Concurrent;
using Volo.Abp.DependencyInjection;

namespace Yi.Abp.Domain.Managers
{
    /// <summary>
    /// 服务级升级/回滚并发互斥锁注册表（Singleton）。
    /// 确保同步与异步升级/回滚接口共享同一把按 ServiceId 隔离的互斥锁，杜绝并发穿透。
    /// </summary>
    public interface IServiceUpgradeLockRegistry
    {
        bool TryAcquire(Guid serviceId);

        void Release(Guid serviceId);

        bool IsLocked(Guid serviceId);
    }

    public class ServiceUpgradeLockRegistry : IServiceUpgradeLockRegistry, ISingletonDependency
    {
        private readonly ConcurrentDictionary<Guid, SemaphoreSlim> _locks = new();

        public ServiceUpgradeLockRegistry()
        {
        }

        public bool TryAcquire(Guid serviceId)
        {
            var semaphore = _locks.GetOrAdd(serviceId, _ => new SemaphoreSlim(1, 1));
            return semaphore.Wait(0);
        }

        public void Release(Guid serviceId)
        {
            if (_locks.TryGetValue(serviceId, out var semaphore))
            {
                try
                {
                    semaphore.Release();
                }
                catch (SemaphoreFullException)
                {
                    // 防止重复释放导致异常
                }
            }
        }

        public bool IsLocked(Guid serviceId)
        {
            return _locks.TryGetValue(serviceId, out var semaphore) && semaphore.CurrentCount == 0;
        }
    }
}
