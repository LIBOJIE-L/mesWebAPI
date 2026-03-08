using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Models.Input_parameter_structure;
using WebApplication1.Models.Interface; // 引入实体类命名空间

namespace WebApplication1.Controllers.Frontquery
{
    /// <summary>
    /// 前端接口控制器
    /// 提供前端页面所需的各类数据接口，包括电芯查询、数据查看、登录和权限验证
    /// </summary>
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class EquipmentController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public EquipmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 前端展示设备状态
        /// </summary>
        /// <param name="request">查询参数（包含code和type）</param>
        /// <returns>返回步骤列表、处理数据、当前步骤索引和总步骤数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="400">参数错误（code或type为空）</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> Status()
        {
            try
            {
                var items = await _context.equipment_status
                    .ToListAsync();

                return Ok(new
                {
                    code = 200,
                    tableData = items,
                });
            }
            catch (Exception ex)
            {
                var errorMessage = ex.Message;
                // 解析 EF Core 保存异常的内部错误
                if (ex is DbUpdateException dbEx)
                {
                    var inner = dbEx.InnerException;
                    // 找到最内层的异常（可能有多层嵌套）
                    while (inner?.InnerException != null)
                    {
                        inner = inner.InnerException;
                    }
                    errorMessage = inner?.Message ?? errorMessage;
                }
                return StatusCode(500, new
                {
                    code = 500,
                    message = "处理失败：" + errorMessage,
                });
            }
        }

        /// <summary>
        /// 前端展示设备报警
        /// </summary>
        /// <param name="request">查询参数（包含code和type）</param>
        /// <returns>返回步骤列表、处理数据、当前步骤索引和总步骤数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="400">参数错误（code或type为空）</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> Alarm([FromBody] AlarmRequest request)
        {
            try
            {
                var items = await _context.equipment_alarm
                    .OrderByDescending(alarm => alarm.create_time) // 按报警时间倒序，确保最新的在前面
                    .Take(request.quantity) 
                    .ToListAsync();

                items.Reverse();

                return Ok(new
                {
                    code = 200,
                    tableData = items,
                });
            }
            catch (Exception ex)
            {
                var errorMessage = ex.Message;
                // 解析 EF Core 保存异常的内部错误
                if (ex is DbUpdateException dbEx)
                {
                    var inner = dbEx.InnerException;
                    // 找到最内层的异常（可能有多层嵌套）
                    while (inner?.InnerException != null)
                    {
                        inner = inner.InnerException;
                    }
                    errorMessage = inner?.Message ?? errorMessage;
                }
                return StatusCode(500, new
                {
                    code = 500,
                    message = "处理失败：" + errorMessage,
                });
            }
        }

    }
}
