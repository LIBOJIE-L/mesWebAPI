using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;

namespace WebApplication1.background
{
    /// <summary>
    /// 单例心跳后台服务：全局唯一实例，负责定时重置设备心跳状态
    /// </summary>
    public class HeartbeatBackgroundService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory; // 用于创建DbContext作用域
        private System.Timers.Timer _heartbeatTimer;
        private const int HeartbeatInterval = 13000; 
        private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1); // 防止并发执行

        // 注入IServiceScopeFactory（创建DbContext）、ILogService、ILogger
        public HeartbeatBackgroundService(
            IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory ?? throw new ArgumentNullException(nameof(scopeFactory));
        }

        /// <summary>
        /// 服务启动：初始化定时器
        /// </summary>
        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {

            // 初始化定时器
            _heartbeatTimer = new System.Timers.Timer(HeartbeatInterval)
            {
                AutoReset = true, // 自动重置（执行后重新开始计时）
                Enabled = true    // 启动定时器
            };
            _heartbeatTimer.Elapsed += async (sender, e) => await OnHeartbeatElapsed(stoppingToken);

            // 监听服务停止信号（应用关闭时释放资源）
            stoppingToken.Register(() =>
            {
                _heartbeatTimer.Enabled = false;
                _heartbeatTimer.Dispose();
                _semaphore.Dispose();
            });

            return Task.CompletedTask;
        }

        /// <summary>
        /// 定时器触发：执行心跳重置逻辑
        /// </summary>
        private async Task OnHeartbeatElapsed(CancellationToken stoppingToken)
        {
            // 1. 防止并发：同一时间只允许1个线程执行心跳重置
            await _semaphore.WaitAsync(stoppingToken);

            try
            {
                // 2. 创建DbContext作用域（避免单例服务持有DbContext导致的资源泄漏）
                using (var scope = _scopeFactory.CreateScope())
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                    // 3. 高效批量更新（无需查询所有数据到内存，直接执行SQL更新）
                    int updatedCount = await dbContext.equipment_status
                        .ExecuteUpdateAsync(
                            setters => setters.SetProperty(item => item.heartbeat, "0"),
                            stoppingToken // 支持服务停止时取消操作
                        );

                }
            }
            catch (Exception ex)
            {

            }
            finally
            {
                // 6. 释放信号量（允许下一次执行）
                _semaphore.Release();
            }
        }

        /// <summary>
        /// 释放资源（确保定时器和信号量被销毁）
        /// </summary>
        public override void Dispose()
        {
            _heartbeatTimer?.Dispose();
            _semaphore?.Dispose();
            base.Dispose();
        }
    }
}
