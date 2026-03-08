using Microsoft.AspNetCore.Http;
using System;
using System.Threading.Tasks;
using WebApplication1.Models;

/// <summary>
/// 日志服务接口
/// </summary>
public interface ILogService
{
    /// <summary>
    /// 初始化日志（接口开始时调用）
    /// </summary>
    /// <param name="interfaceName">接口名称</param>
    /// <param name="requestParams">请求参数（对象）</param>
    /// <param name="httpContext">Http上下文（用于获取IP）</param>
    /// <returns>初始化后的日志对象</returns>
    Loginfo InitLog(string interfaceName, object requestParams, HttpContext httpContext);

    /// <summary>
    /// 完成日志（接口结束时调用）
    /// </summary>
    /// <param name="log">初始化的日志对象</param>
    /// <param name="responseResult">响应结果（对象）</param>
    /// <param name="isSuccess">请求是否成功</param>
    /// <param name="exception">异常信息（可为null）</param>
    Task CompleteLogAsync(Loginfo log, object responseResult);

    /// <summary>
    /// 异步写入日志
    /// </summary>
    /// <param name="log">日志对象</param>
    Task WriteLogAsync(Loginfo log);
}
