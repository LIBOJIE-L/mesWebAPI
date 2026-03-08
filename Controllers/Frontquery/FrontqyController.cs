using DocumentFormat.OpenXml.Office2016.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Linq;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Models.Input_parameter_structure;
using WebApplication1.Models.Interface; // 引入实体类命名空间

namespace WebApplication1.Controllers.Frontquery
{
    /// <summary>
    /// 前端接口控制器
    /// 提供前端页面所需的各类数据接口，包括电芯查询、数据查看
    /// </summary>
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class FrontqyController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public FrontqyController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 工序表读取
        /// </summary>
        /// <param name="request">查询参数（包含code和type）</param>
        /// <returns>返回步骤列表、处理数据、当前步骤索引和总步骤数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="400">参数错误（code或type为空）</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> processget([FromBody] TablegetRequest request)
        {
            try
            {
                var query = _context.process_info.AsQueryable();
                var totalCount = await query.CountAsync();
                int skipCount = (request.currentPage - 1) * request.currentchange;

                var items = await query
                    .Skip(skipCount)
                    .Take(request.currentchange)
                    .ToListAsync();

                return Ok(new
                {
                    code = 200,
                    tableData = items,
                    total = totalCount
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
                    error = errorMessage  // 这里会显示具体原因，如字段超长、约束冲突等
                });
            }
        }

        /// <summary>
        /// 流程表读取
        /// </summary>
        /// <param name="request">查询参数（包含code和type）</param>
        /// <returns>返回步骤列表、处理数据、当前步骤索引和总步骤数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="400">参数错误（code或type为空）</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> flowget([FromBody] TablegetRequest request)
        {
            try
            {
                var query = _context.process_flow.AsQueryable();
                var totalCount = await query.CountAsync();
                int skipCount = (request.currentPage - 1) * request.currentchange;

                var items = await query
                    .Skip(skipCount)
                    .Take(request.currentchange)
                    .ToListAsync();

                return Ok(new
                {
                    code = 200,
                    tableData = items,
                    total = totalCount
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { code = 500, message = "处理失败" + ex.Message });
            }
        }

        /// <summary>
        /// 配方表读取
        /// </summary>
        /// <param name="request">查询参数（包含code和type）</param>
        /// <returns>返回步骤列表、处理数据、当前步骤索引和总步骤数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="400">参数错误（code或type为空）</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> recipeget([FromBody] TablegetRequest request)
        {
            try
            {
                var query = _context.recipe.AsQueryable();
                var totalCount = await query.CountAsync();
                int skipCount = (request.currentPage - 1) * request.currentchange;

                var items = await query
                    .Skip(skipCount)
                    .Take(request.currentchange)
                    .ToListAsync();

                return Ok(new
                {
                    code = 200,
                    tableData = items,
                    total = totalCount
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
                    error = errorMessage  // 这里会显示具体原因，如字段超长、约束冲突等
                });
            }
        }


        /// <summary>
        ///  首件配方表读取
        /// </summary>
        /// <param name="request">查询参数（包含code和type）</param>
        /// <returns>返回步骤列表、处理数据、当前步骤索引和总步骤数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="400">参数错误（code或type为空）</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> firstrecipeget([FromBody] TablegetRequest request)
        {
            try
            {
                var query = _context.first_piece.AsQueryable();
                var totalCount = await query.CountAsync();
                int skipCount = (request.currentPage - 1) * request.currentchange;

                var items = await query
                    .Skip(skipCount)
                    .Take(request.currentchange)
                    .ToListAsync();

                return Ok(new
                {
                    code = 200,
                    tableData = items,
                    total = totalCount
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
                    error = errorMessage  // 这里会显示具体原因，如字段超长、约束冲突等
                });
            }
        }

        /// <summary>
        /// 工单表读取
        /// </summary>
        /// <param name="request">查询参数（包含code和type）</param>
        /// <returns>返回步骤列表、处理数据、当前步骤索引和总步骤数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="400">参数错误（code或type为空）</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> workget([FromBody] TablegetRequest request)
        {
            try
            {
                var query = _context.work_order_info.AsQueryable();
                var totalCount = await query.CountAsync();
                int skipCount = (request.currentPage - 1) * request.currentchange;

                var items = await query
                    .Skip(skipCount)
                    .Take(request.currentchange)
                    .ToListAsync();

                return Ok(new
                {
                    code = 200,
                    tableData = items,
                    total = totalCount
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
                    error = errorMessage  // 这里会显示具体原因，如字段超长、约束冲突等
                });
            }
        }

        /// <summary>
        /// BOM表读取
        /// </summary>
        /// <param name="request">查询参数（包含code和type）</param>
        /// <returns>返回步骤列表、处理数据、当前步骤索引和总步骤数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="400">参数错误（code或type为空）</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> bomget([FromBody] TablegetRequest request)
        {
            try
            {
                var query = _context.bom_info.AsQueryable();
                var totalCount = await query.CountAsync();
                int skipCount = (request.currentPage - 1) * request.currentchange;

                var items = await query
                    .Skip(skipCount)
                    .Take(request.currentchange)
                    .ToListAsync();

                return Ok(new
                {
                    code = 200,
                    tableData = items,
                    total = totalCount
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
                    error = errorMessage  // 这里会显示具体原因，如字段超长、约束冲突等
                });
            }
        }


        /// <summary>
        /// 规则表读取
        /// </summary>
        /// <param name="request">查询参数（包含code和type）</param>
        /// <returns>返回步骤列表、处理数据、当前步骤索引和总步骤数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="400">参数错误（code或type为空）</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> ruleget([FromBody] TablegetRequest request)
        {
            try
            {
                var query = _context.rule_management.AsQueryable();
                var totalCount = await query.CountAsync();
                int skipCount = (request.currentPage - 1) * request.currentchange;

                var items = await query
                    .Skip(skipCount)
                    .Take(request.currentchange)
                    .ToListAsync();

                return Ok(new
                {
                    code = 200,
                    tableData = items,
                    total = totalCount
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
                    error = errorMessage  // 这里会显示具体原因，如字段超长、约束冲突等
                });
            }
        }

        /// <summary>
        /// 用户表读取
        /// </summary>
        /// <param name="request">查询参数（包含code和type）</param>
        /// <returns>返回步骤列表、处理数据、当前步骤索引和总步骤数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="400">参数错误（code或type为空）</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> userget([FromBody] TablegetRequest request)
        {
            try
            {
                var query = _context.user.AsQueryable();
                var totalCount = await query.CountAsync();
                int skipCount = (request.currentPage - 1) * request.currentchange;

                var items = await query
                    .Skip(skipCount)
                    .Take(request.currentchange)
                    .ToListAsync();

                return Ok(new
                {
                    code = 200,
                    tableData = items,
                    total = totalCount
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
                    error = errorMessage  // 这里会显示具体原因，如字段超长、约束冲突等
                });
            }
        }

        /// <summary>
        /// 过站数据读取
        /// </summary>
        /// <param name="request">查询参数（包含code和type）</param>
        /// <returns>返回步骤列表、处理数据、当前步骤索引和总步骤数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="400">参数错误（code或type为空）</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> stopoverdataget([FromBody] StopoverDataViewRequest request)
        {
            try
            {

                // 直接使用实体类的属性
                var query = _context.stopover_data_table.AsQueryable();

                if (!string.IsNullOrEmpty(request.Code))
                    query = query.Where(c => c.code == request.Code);

                if (!string.IsNullOrEmpty(request.Devicecode))
                    query = query.Where(c => c.Devicecode == request.Devicecode);

                if (!string.IsNullOrEmpty(request.Type))
                    query = query.Where(c => c.type == request.Type);

                if (!string.IsNullOrEmpty(request.StartDate) && DateTime.TryParse(request.StartDate, out DateTime startDate))
                    query = query.Where(c => c.create_time >= startDate);

                if (!string.IsNullOrEmpty(request.EndDate) && DateTime.TryParse(request.EndDate, out DateTime endDate))
                    query = query.Where(c => c.create_time <= endDate);

                if (!string.IsNullOrEmpty(request.repair))
                    query = query.Where(c => c.is_repair == int.Parse(request.repair));

                if (!string.IsNullOrEmpty(request.result))
                    query = query.Where(c => c.paramResult == request.result);

                var totalCount = await query.CountAsync();
                int skipCount = (request.CurrentPage - 1) * request.CurrentChange;

                var items = await query
                    .Skip(skipCount)
                    .Take(request.CurrentChange)
                    .ToListAsync();
                return Ok(new
                {
                    code = 200,
                    tableData = items,
                    total = totalCount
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
        /// 首件记录数据读取
        /// </summary>
        /// <param name="request">查询参数（包含code和type）</param>
        /// <returns>返回步骤列表、处理数据、当前步骤索引和总步骤数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="400">参数错误（code或type为空）</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> firststopoverdataget([FromBody] StopoverDataViewRequest request)
        {
            try
            {

                // 直接使用实体类的属性
                var query = _context.firstpieceof_data.AsQueryable();

                if (!string.IsNullOrEmpty(request.Code))
                    query = query.Where(c => c.code == request.Code);

                if (!string.IsNullOrEmpty(request.Devicecode))
                    query = query.Where(c => c.Devicecode == request.Devicecode);

                if (!string.IsNullOrEmpty(request.Type))
                    query = query.Where(c => c.type == request.Type);

                if (!string.IsNullOrEmpty(request.StartDate) && DateTime.TryParse(request.StartDate, out DateTime startDate))
                    query = query.Where(c => c.create_time >= startDate);

                if (!string.IsNullOrEmpty(request.EndDate) && DateTime.TryParse(request.EndDate, out DateTime endDate))
                    query = query.Where(c => c.create_time <= endDate);

                if (!string.IsNullOrEmpty(request.repair))
                    query = query.Where(c => c.is_repair == int.Parse(request.repair));

                if (!string.IsNullOrEmpty(request.result))
                    query = query.Where(c => c.paramResult == request.result);

                var totalCount = await query.CountAsync();
                int skipCount = (request.CurrentPage - 1) * request.CurrentChange;

                var items = await query
                    .Skip(skipCount)
                    .Take(request.CurrentChange)
                    .ToListAsync();
                return Ok(new
                {
                    code = 200,
                    tableData = items,
                    total = totalCount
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
        /// 电芯出厂数据读取
        /// </summary>
        /// <param name="request">查询参数（包含code和type）</param>
        /// <returns>返回步骤列表、处理数据、当前步骤索引和总步骤数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="400">参数错误（code或type为空）</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> factorydataget([FromBody] FactorydataViewRequest request)
        {
            try
            {

                // 直接使用实体类的属性
                var query = _context.cell_factory_data.AsQueryable();

                if (!string.IsNullOrEmpty(request.Code))
                    query = query.Where(c => c.code == request.Code);

                if (!string.IsNullOrEmpty(request.gears))
                    query = query.Where(c => c.gears == request.gears);

                if (!string.IsNullOrEmpty(request.capacity))
                    query = query.Where(c => c.capacity == request.capacity);

                if (!string.IsNullOrEmpty(request.StartDate) && DateTime.TryParse(request.StartDate, out DateTime startDate))
                    query = query.Where(c => c.test_time >= startDate);

                if (!string.IsNullOrEmpty(request.EndDate) && DateTime.TryParse(request.EndDate, out DateTime endDate))
                    query = query.Where(c => c.test_time <= endDate);

                if (!string.IsNullOrEmpty(request.voltage))
                    query = query.Where(c => c.voltage == request.voltage);

                if (!string.IsNullOrEmpty(request.resistance))
                    query = query.Where(c => c.resistance == request.resistance);

                if (!string.IsNullOrEmpty(request.manufacturers))
                    query = query.Where(c => c.manufacturers == request.manufacturers);

                var totalCount = await query.CountAsync();
                int skipCount = (request.CurrentPage - 1) * request.CurrentChange;

                var items = await query
                    .Skip(skipCount)
                    .Take(request.CurrentChange)
                    .ToListAsync();
                return Ok(new
                {
                    code = 200,
                    tableData = items,
                    total = totalCount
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
        /// 物料绑定数据读取
        /// </summary>
        /// <param name="request">查询参数（包含code和type）</param>
        /// <returns>返回步骤列表、处理数据、当前步骤索引和总步骤数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="400">参数错误（code或type为空）</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> MaterialbindingGet([FromBody] MaterialbindingRequest request)
        {
            try
            {

                // 直接使用实体类的属性
                var query = _context.individual_materials.AsQueryable();

                if (!string.IsNullOrEmpty(request.materialSn))
                    query = query.Where(c => c.materialSn == request.materialSn);

                if (!string.IsNullOrEmpty(request.SNcode))
                    query = query.Where(c => c.SNcode == request.SNcode);

                if (!string.IsNullOrEmpty(request.Type))
                    query = query.Where(c => c.type == request.Type);

                if (!string.IsNullOrEmpty(request.StartDate) && DateTime.TryParse(request.StartDate, out DateTime startDate))
                    query = query.Where(c => c.create_time >= startDate);

                if (!string.IsNullOrEmpty(request.EndDate) && DateTime.TryParse(request.EndDate, out DateTime endDate))
                    query = query.Where(c => c.create_time <= endDate);

                var totalCount = await query.CountAsync();
                int skipCount = (request.CurrentPage - 1) * request.CurrentChange;

                var items = await query
                    .Skip(skipCount)
                    .Take(request.CurrentChange)
                    .ToListAsync();
                return Ok(new
                {
                    code = 200,
                    tableData = items,
                    total = totalCount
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
        /// 托盘绑定数据读取
        /// </summary>
        /// <param name="request">查询参数（包含code和type）</param>
        /// <returns>返回步骤列表、处理数据、当前步骤索引和总步骤数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="400">参数错误（code或type为空）</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> TraybindingGet([FromBody] TraybindingRequest request)
        {
            try
            {

                // 直接使用实体类的属性
                var query = _context.pallet_binding.AsQueryable();

                if (!string.IsNullOrEmpty(request.code))
                    query = query.Where(c => c.code == request.code);

                if (!string.IsNullOrEmpty(request.traycode))
                    query = query.Where(c => c.traycode == request.traycode);

                var totalCount = await query.CountAsync();
                int skipCount = (request.CurrentPage - 1) * request.CurrentChange;

                var items = await query
                    .Skip(skipCount)
                    .Take(request.CurrentChange)
                    .ToListAsync();
                return Ok(new
                {
                    code = 200,
                    tableData = items,
                    total = totalCount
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
        /// 工序菜单列表
        /// </summary>
        /// <param name="request">查询参数（包含code和type）</param>
        /// <returns>返回步骤列表、处理数据、当前步骤索引和总步骤数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="400">参数错误（code或type为空）</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> processmenulist([FromBody] menulistRequest request)
        {
            try
            {
                //工序列表
                var processItems = await _context.process_info.Where(c => c.process_type == request.gettype).ToListAsync();

                //工艺流程列表
                var process = await _context.process_flow.ToListAsync();

                //配方列表
                var recipe = await _context.recipe.ToListAsync();

                //首件配方列表
                var firstrecipe = await _context.first_piece.ToListAsync();

                //物料列表
                var material = await _context.bom_info.Where(c => c.materialtype == request.materialtype).ToListAsync();
                return Ok(new
                {
                    code = 200,
                    menulist = processItems,
                    psmenulist = process,
                    recipemenulist = recipe,
                    materiallist = material,
                    firstrecipelist = firstrecipe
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
                    error = errorMessage  // 这里会显示具体原因，如字段超长、约束冲突等
                });
            }
        }

        /// <summary>
        /// 查询产品详情进度
        /// </summary>
        /// <param name="request">查询参数（包含code和type）</param>
        /// <returns>返回步骤列表、处理数据、当前步骤索引和总步骤数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="400">参数错误（code或type为空）</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> Progresscheck([FromBody] ProgressCheckRequest request)
        {
            try
            {
                // 直接使用实体类的属性（自动验证必填项，由[ApiController]特性完成）
                string? code = request.Code;
                string? type = request.Type;

                List<ProcessItem> processItems = new List<ProcessItem>();
                var materialItems = await _context.individual_materials.Where(c => c.SNcode == code).ToListAsync();//获取绑定信息
                switch (type)
                {
                    case "Cell":


                        processItems = await _context.cell_data
                            .Where(c => c.code == code)
                            .Select(c => new ProcessItem
                            {
                                station_name = c.station_name,
                                station_code = c.station_code,
                                start_time = c.start_time,
                                end_time = c.end_time,
                                process_status = c.process_status,
                                is_repair = c.is_repair,
                                process_data = c.process_data
                            })
                            .ToListAsync();
                        break;
                    case "Model":
                        processItems = await _context.module_data
                            .Where(c => c.code == code)
                            .Select(c => new ProcessItem
                            {
                                station_name = c.station_name,
                                station_code = c.station_code,
                                start_time = c.start_time,
                                end_time = c.end_time,
                                process_status = c.process_status,
                                is_repair = c.is_repair,
                                process_data = c.process_data
                            })
                            .ToListAsync();
                        break;
                    case "Pack":
                        processItems = await _context.pack_data
                            .Where(c => c.code == code)
                            .Select(c => new ProcessItem
                            {
                                station_name = c.station_name,
                                station_code = c.station_code,
                                start_time = c.start_time,
                                end_time = c.end_time,
                                process_status = c.process_status,
                                is_repair = c.is_repair,
                                process_data = c.process_data
                            })
                            .ToListAsync();
                        break;
                    case "Subordinate":
                        processItems = await _context.subordinate
                            .Where(c => c.code == code)
                            .Select(c => new ProcessItem
                            {
                                station_name = c.station_name,
                                station_code = c.station_code,
                                start_time = c.start_time,
                                end_time = c.end_time,
                                process_status = c.process_status,
                                is_repair = c.is_repair,
                                process_data = c.process_data
                            })
                            .ToListAsync();
                        break;
                    case "Subordinate2":
                        processItems = await _context.subordinate2
                            .Where(c => c.code == code)
                            .Select(c => new ProcessItem
                            {
                                station_name = c.station_name,
                                station_code = c.station_code,
                                start_time = c.start_time,
                                end_time = c.end_time,
                                process_status = c.process_status,
                                is_repair = c.is_repair,
                                process_data = c.process_data
                            })
                            .ToListAsync();
                        break;
                    case "Subordinate3":
                        processItems = await _context.subordinate3
                            .Where(c => c.code == code)
                            .Select(c => new ProcessItem
                            {
                                station_name = c.station_name,
                                station_code = c.station_code,
                                start_time = c.start_time,
                                end_time = c.end_time,
                                process_status = c.process_status,
                                is_repair = c.is_repair,
                                process_data = c.process_data
                            })
                            .ToListAsync();
                        break;
                    default:
                        processItems = new List<ProcessItem>(); // 默认为空列表
                        break;
                }


                var allRecords = await _context.process_info
                   .Where(c => c.process_type == type)
                   .OrderBy(c => c.sort_order)  // 按 id 升序排列
                   .ToListAsync();

                List<object> liststeps = new List<object>();
                List<object> listprocessdata = new List<object>();
                int index = 0;

                foreach (var item in allRecords)
                {
                    var result = processItems.Where(itemd => itemd.station_name == item.wk_nm).ToList();
                    if (result.Count == 0)
                    {
                        liststeps.Add(new { title = item.wk_cd, description = item.wk_nm, status = "wait" });
                        continue;
                    }

                    string Sstatus = result[0].process_status == 1 ? "success"
                        : result[0].process_status == 2 ? "error" : "wait";

                    index++;
                    liststeps.Add(new { title = item.wk_cd, description = result[0].station_name, status = Sstatus });
                }

                return Ok(new
                {
                    code = 200,
                    steps = liststeps,
                    processdata = processItems,
                    materialdata = materialItems,
                    activeStep = index,
                    count = allRecords.Count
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
        /// 分页查询生产数据
        /// </summary>
        /// <param name="request">查询参数（支持条码、工单、时间范围和分页）</param>
        /// <returns>返回分页数据和总条数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> Dataview([FromBody] DataViewRequest request)
        {
            try
            {
                // 直接使用实体类的属性
                var query = _context.birthProcessInfo.AsQueryable();

                if (!string.IsNullOrEmpty(request.Code))
                    query = query.Where(c => c.code == request.Code);

                if (!string.IsNullOrEmpty(request.Work))
                    query = query.Where(c => c.work_order == request.Work);

                if (!string.IsNullOrEmpty(request.StartDate) && DateTime.TryParse(request.StartDate, out DateTime startDate))
                    query = query.Where(c => c.start_time >= startDate);

                if (!string.IsNullOrEmpty(request.EndDate) && DateTime.TryParse(request.EndDate, out DateTime endDate))
                    query = query.Where(c => c.end_time <= endDate);

                if (!string.IsNullOrEmpty(request.Type))
                    query = query.Where(c => c.code_type == request.Type);

                var totalCount = await query.CountAsync();
                int skipCount = (request.CurrentPage - 1) * request.CurrentChange;

                var items = await query
                    .Skip(skipCount)
                    .Take(request.CurrentChange)
                    .Select(c => new
                    {
                        c.code,
                        c.work_order,
                        c.code_type,
                        c.status,
                        c.start_time,
                        c.end_time,
                        c.code_name,
                        c.craft_code,
                        c.productCode
                    })
                    .ToListAsync();

                return Ok(new
                {
                    code = 200,
                    tableData = items,
                    total = totalCount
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
        /// 终端调用接口日志读取
        /// </summary>
        /// <param name="request">查询参数（包含code和type）</param>
        /// <returns>返回步骤列表、处理数据、当前步骤索引和总步骤数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="400">参数错误（code或type为空）</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> InterfaceLog([FromBody] InterfaceLogRequest request)
        {
            try
            {
                // 直接使用实体类的属性
                var query = _context.loginfo.AsQueryable();

                if (!string.IsNullOrEmpty(request.IP))
                    query = query.Where(c => c.IP == request.IP);

                if (!string.IsNullOrEmpty(request.InterfaceName))
                    query = query.Where(c => c.Interface_name == request.InterfaceName);

                if (!string.IsNullOrEmpty(request.StartDate) && DateTime.TryParse(request.StartDate, out DateTime startDate))
                    query = query.Where(c => c.create_time >= startDate);

                if (!string.IsNullOrEmpty(request.EndDate) && DateTime.TryParse(request.EndDate, out DateTime endDate))
                    query = query.Where(c => c.create_time <= endDate);

                var totalCount = await query.CountAsync();
                int skipCount = (request.CurrentPage - 1) * request.CurrentChange;

                var items = await query
                    .Skip(skipCount)
                    .Take(request.CurrentChange)
                    .ToListAsync();

                return Ok(new
                {
                    code = 200,
                    tableData = items,
                    total = totalCount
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
        /// 条码管理读取
        /// </summary>
        /// <param name="request">查询参数（包含code和type）</param>
        /// <returns>返回步骤列表、处理数据、当前步骤索引和总步骤数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="400">参数错误（code或type为空）</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> Barcodemanagement([FromBody] BarcodemanagementRequest request)
        {
            try
            {
                // 直接使用实体类的属性
                var query = _context.barcode_management.AsQueryable();

                var totalCount = await query.CountAsync();
                int skipCount = (request.CurrentPage - 1) * request.CurrentChange;

                var items = await query
                    .Skip(skipCount)
                    .Take(request.CurrentChange)
                    .ToListAsync();

                return Ok(new
                {
                    code = 200,
                    tableData = items,
                    total = totalCount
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
        /// 上料托盘数据查询
        /// </summary>
        /// <param name="request">查询参数（支持条码、工单、时间范围和分页）</param>
        /// <returns>返回分页数据和总条数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> Traydataquery([FromBody] TraydataqueryRequest request)
        {
            try
            {
                // 直接使用实体类的属性
                var query = _context.feeding_tray_record.AsQueryable();

                if (!string.IsNullOrEmpty(request.Code))
                    query = query.Where(c => c.traycode == request.Code);

                if (!string.IsNullOrEmpty(request.StartDate) && DateTime.TryParse(request.StartDate, out DateTime startDate))
                    query = query.Where(c => c.repair_time >= startDate);

                if (!string.IsNullOrEmpty(request.EndDate) && DateTime.TryParse(request.EndDate, out DateTime endDate))
                    query = query.Where(c => c.repair_time <= endDate);

                var totalCount = await query.CountAsync();
                int skipCount = (request.CurrentPage - 1) * request.CurrentChange;

                var items = await query
                    .Skip(skipCount)
                    .Take(request.CurrentChange)
                    .ToListAsync();

                return Ok(new
                {
                    code = 200,
                    tableData = items,
                    total = totalCount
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
