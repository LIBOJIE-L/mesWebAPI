using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Filters
{
    /// <summary>
    /// 异步全局模型验证过滤器：统一错误响应+数据库日志写入
    /// </summary>
    public class ModelValidationFilter : IAsyncActionFilter
    {
        private readonly ILogService _logService;
        // 1. 定义需要写入日志的控制器白名单（支持多个，按需添加）
        private readonly List<string> _logEnabledControllers = new()
        {
            "deviceToMes"
        };
        // 依赖注入日志服务（Scoped生命周期）
        public ModelValidationFilter(ILogService logService)
        {
            _logService = logService ?? throw new ArgumentNullException(
                nameof(logService), "ILogService注入失败，无法初始化过滤器");
        }

        /// <summary>
        /// 异步动作执行拦截（支持await等待日志写入）
        /// </summary>
        public async Task OnActionExecutionAsync(
            ActionExecutingContext context,
            ActionExecutionDelegate next)
        {
            Console.WriteLine($"[过滤器] 进入OnActionExecutionAsync | 接口：{GetInterfaceName(context)}");

            // 仅处理模型验证失败的请求（如Required字段未上传）
            if (!context.ModelState.IsValid && context.ActionDescriptor.RouteValues.TryGetValue("controller", out string currentController))
            {
                // 1. 收集所有验证错误（结构化存储）
                var errorDetails = new Dictionary<string, List<string>>();
                foreach (var kvp in context.ModelState)
                {
                    string fieldName = kvp.Key;
                    List<string> errors = kvp.Value.Errors
                        .Select(error => string.IsNullOrEmpty(error.ErrorMessage)
                            ? "字段验证失败"
                            : error.ErrorMessage)
                        .ToList();

                    errorDetails.Add(fieldName, errors);
                }

                // 2. 构建统一格式错误响应（兼顾前端可读性和调试性）
                var errorMsg = string.Join("; ", errorDetails.SelectMany(kv => kv.Value));
                var errorResponse = new
                {
                    code = 400,
                    message = $"请求参数验证失败：{errorMsg}",
                    //errors = errorDetails, // 前端可解析的字段错误详情
                    //timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"),
                    //traceId = context.HttpContext.TraceIdentifier // 用于关联日志
                };

                // 校验当前控制器是否在白名单内：是则写入日志，否则跳过
                if (_logEnabledControllers.Contains(currentController))
                {
                    try
                    {
                        Loginfo log = _logService.InitLog(
                            interfaceName: GetInterfaceName(context),
                            requestParams: context.ActionArguments, // 记录客户端提交的原始参数
                            httpContext: context.HttpContext // 用于获取客户端IP
                        );

                        // 等待日志写入完成（核心修复：避免火并忘记导致的上下文释放）
                        await _logService.CompleteLogAsync(log, errorResponse);
                    }
                    catch (Exception ex)
                    {
                        // 捕获日志写入异常，避免影响响应返回
                        Console.WriteLine($"[过滤器] 日志写入失败：{ex.Message} | 堆栈：{ex.StackTrace}");
                    }
                }
                else
                {
                    Console.WriteLine($"[日志] 跳过 | 控制器 {currentController} 不在白名单内");
                }
                // 4. 返回统一错误响应给前端（终止后续动作执行）
                context.Result = new BadRequestObjectResult(errorResponse);
                return;
            }
            else
            {
                // 验证通过：继续执行控制器动作
                await next();
            }

        }

        /// <summary>
        /// 获取接口名称（格式：控制器/动作方法，如 deviceToMes/getWorkOrder）
        /// </summary>
        private string GetInterfaceName(ActionExecutingContext context)
        {
            if (context.ActionDescriptor.RouteValues.TryGetValue("controller", out var controller) &&
                context.ActionDescriptor.RouteValues.TryGetValue("action", out var action))
            {
                //return $"{controller}/{action}";
                return $"{action}";
            }
            return "未知接口";
        }
    }
}