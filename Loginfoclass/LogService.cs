using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Threading.Tasks;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Services
{
    public class LogService : ILogService
    {
        private readonly ApplicationDbContext _dbContext;

        // 依赖注入数据库上下文
        public LogService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// 初始化日志（接口开始时调用）
        /// </summary>
        public Loginfo InitLog(string interfaceName, object requestParams, HttpContext httpContext)
        {
            return new Loginfo
            {
                Interface_name = interfaceName,
                IP = GetClientIpAddress(httpContext),
                Request = SerializeObject(requestParams),
                create_time = DateTime.Now // 记录请求开始时间
            };
        }

        /// <summary>
        /// 完成日志（接口结束时调用）
        /// </summary>
        public async Task CompleteLogAsync(Loginfo log, object responseResult)
        {
            // 计算接口耗时并赋值给endtime字段
            var durationMs = Math.Round((DateTime.Now - log.create_time).TotalMilliseconds, 2);
            log.endtime = durationMs.ToString();

            // 处理响应结果（包含状态和异常信息）
            log.response = SerializeObject(new
            {
                data = responseResult,
            });

            // 写入日志到数据库
            await WriteLogAsync(log);
        }

        /// <summary>
        /// 异步写入日志到数据库
        /// </summary>
        public async Task WriteLogAsync(Loginfo log)
        {
            try
            {
                _dbContext.loginfo.Add(log);
                await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // 数据库写入失败时，降级写入本地文件
                await WriteLogToFileAsync(log, ex);
            }
        }

        /// <summary>
        /// 获取客户端IP地址
        /// </summary>
        private string GetClientIpAddress(HttpContext httpContext)
        {
            if (httpContext == null)
                return "未知IP";

            // 优先从代理头获取IP（适用于反向代理场景）
            var ip = httpContext.Request.Headers["X-Forwarded-For"].ToString();
            if (!string.IsNullOrEmpty(ip))
            {
                // X-Forwarded-For可能包含多个IP，取第一个
                return ip.Split(',')[0].Trim();
            }

            // 从直接连接获取IP
            ip = httpContext.Connection.RemoteIpAddress?.ToString();
            if (ip?.StartsWith("::ffff:") == true)
            {
                // 处理IPv6格式的IPv4地址
                ip = ip.Substring(7);
            }
            // 处理本地IPv6回环地址（::1 → 127.0.0.1）
            if (ip == "::1")
            {
                return "127.0.0.1";
            }

            return ip ?? "未知IP";
        }

        /// <summary>
        /// 对象序列化为JSON字符串（处理循环引用）
        /// </summary>
        private string SerializeObject(object obj)
        {
            if (obj == null)
                return string.Empty;

            try
            {
                return JsonConvert.SerializeObject(obj, new JsonSerializerSettings
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                    DateFormatString = "yyyy-MM-dd HH:mm:ss",
                    Formatting = Formatting.Indented
                });
            }
            catch (Exception ex)
            {
                return $"序列化失败: {ex.Message} | 原始对象: {obj.ToString()}";
            }
        }

        /// <summary>
        /// 日志写入数据库失败时，写入本地文件
        /// </summary>
        private async Task WriteLogToFileAsync(Loginfo log, Exception dbException)
        {
            try
            {
                var logDir = Path.Combine(AppContext.BaseDirectory, "Logs");
                if (!Directory.Exists(logDir))
                {
                    Directory.CreateDirectory(logDir);
                }

                var fileName = $"Log_{DateTime.Now:yyyyMMdd}.txt";
                var filePath = Path.Combine(logDir, fileName);

                var logContent = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 日志写入数据库失败: {dbException.Message}\r\n" +
                                 $"日志内容: {JsonConvert.SerializeObject(log)}\r\n" +
                                 $"--------------------------------------------------\r\n";

                await File.AppendAllTextAsync(filePath, logContent);
            }
            catch { /* 防止日志写入失败导致的二次异常 */ }
        }
    }
}
