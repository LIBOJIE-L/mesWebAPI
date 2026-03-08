using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.EMMA;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Office2010.Word;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Models.Input_parameter_structure;
using WebApplication1.Models.Interface; // 引入实体类命名空间

namespace WebApplication1.Controllers.Frontend
{
    /// <summary>
    /// 前端接口控制器
    /// 提供前端页面所需的各类数据接口，包括电芯查询、数据查看、登录和权限验证
    /// </summary>
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class FrontweController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public FrontweController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 工序配置写入
        /// </summary>
        /// <param name="request">查询参数（包含code和type）</param>
        /// <returns>返回步骤列表、处理数据、当前步骤索引和总步骤数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="400">参数错误（code或type为空）</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> process([FromBody] ProcesswriteRequest request)
        {
            try
            {

                switch (request.operationtype)
                {

                    case "1": // 添加
                        var existingProcess = await _context.process_info
                            .FirstOrDefaultAsync(p => p.wk_cd == request.processcode);
                        if (existingProcess != null)
                        {
                            return Ok(new { code = 500, message = "工序编号已存在，无法再次添加" });
                        }

                        int maxSortOrder = await _context.process_info
                            .MaxAsync(p => (int?)p.sort_order) ?? 0; // 若表为空，默认0

                        var newProcess = new Process_info
                        {
                            wk_cd = request.processcode,
                            wk_nm = request.processname,
                            admin_id = request.creator,
                            create_time = DateTime.Now,
                            process_type = request.type,
                            sort_order = maxSortOrder + 1
                        };

                        _context.process_info.Add(newProcess);
                        await _context.SaveChangesAsync();

                        return Ok(new { code = 200, message = "添加成功" });
                    case "2":// 修改
                             // 先查询需要修改的数据
                        var itemsToUpdate = await _context.process_info
                            .Where(c => c.process_id == request.id)
                            .ToListAsync();
                        if (!itemsToUpdate.Any())
                        {
                            return Ok(new
                            {
                                code = 500,
                                message = "没有查询到需要修改的参数"
                            });// 没有需要更新的数据
                        }

                        // 执行修改操作
                        foreach (var item in itemsToUpdate)
                        {
                            item.wk_cd = request.processcode;
                            item.wk_nm = request.processname;
                            item.process_type = request.type;
                        }

                        // 保存更改
                        int index = await _context.SaveChangesAsync(); // 返回受影响的行数
                        return Ok(new
                        {
                            code = 200,
                            message = "",
                            index = index
                        });
                    case "3":// 删除
                        int deletedCount = await _context.process_info
                            // 使用 Contains 匹配多个值（相当于 SQL 中的 IN 关键字）
                            .Where(c => request.deletelist.Contains(c.wk_cd))
                            .ExecuteDeleteAsync();

                        return Ok(new
                        {
                            code = 200,
                            message = ""
                        });
                    case "4"://排序
                        if (request.deletelist == null || !request.deletelist.Any())
                        {
                            return Ok(new
                            {
                                code = 500,
                                message = "排序列表不能为空，请传递有效的工序编号列表"
                            });
                        }

                        // 批量查询需要更新排序的工序（避免循环查库，提升性能）
                        var processToSort = await _context.process_info
                            .Where(p => request.deletelist.Contains(p.wk_cd))
                            .ToListAsync();

                        var existingCodes = processToSort.Select(p => p.wk_cd).ToList();
                        var notFoundCodes = request.deletelist.Except(existingCodes).ToList();
                        if (notFoundCodes.Any())
                        {
                            return Ok(new
                            {
                                code = 500,
                                message = $"以下工序编号不存在，排序失败：{string.Join(",", notFoundCodes)}"
                            });
                        }

                        for (int i = 0; i < request.deletelist.Count; i++)
                        {
                            var processCode = request.deletelist[i];
                            var process = processToSort.First(p => p.wk_cd == processCode);
                            process.sort_order = i + 1;
                        }

                        int updatedCount = await _context.SaveChangesAsync();

                        return Ok(new
                        {
                            code = 200,
                            message = "排序成功",
                        });
                    default:
                        return Ok(new
                        {
                            code = 500,
                            message = "未读取到操作类型"
                        });
                }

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
        /// 工艺流程写入
        /// </summary>
        /// <param name="request">请求体</param>
        /// <returns>返回分页数据和总条数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> writeflow([FromBody] WriteflowRequest request)
        {
            try
            {
                switch (request.type)
                {
                    case "1"://写入
                             // 先查询是否存在相同工序编号的数据
                        var existingProcess = await _context.process_flow
                            .FirstOrDefaultAsync(p => p.flow_code == request.flow_code);

                        if (existingProcess != null)
                        {
                            return Ok(new
                            {
                                code = 500,
                                message = "工序编号已存在，无法再次添加",
                            });
                        }

                        var newModuleDataList = new List<Process_flow>
                        {
                          new Process_flow
                          {
                            flow_code = request.flow_code,
                            flow_name =request.flow_name,
                            admin_id =request.admin_id,
                            create_time = DateTime.Now,
                            flowdata = request.flowdata,
                          },
                        };
                        // 添加到数据库上下文
                        _context.process_flow.AddRange(newModuleDataList);
                        // 保存到数据库
                        await _context.SaveChangesAsync();


                        return Ok(new
                        {
                            code = 200,
                            message = ""
                        });
                    case "2"://修改
                             // 先查询需要修改的数据
                        var itemsToUpdate = await _context.process_flow
                            .Where(c => c.id == request.id)
                            .ToListAsync();
                        if (!itemsToUpdate.Any())
                        {
                            return Ok(new
                            {
                                code = 500,
                                message = "没有查询到需要修改的参数"
                            });// 没有需要更新的数据
                        }

                        // 执行修改操作
                        foreach (var item in itemsToUpdate)
                        {
                            item.flow_code = request.flow_code;
                            item.flow_name = request.flow_name;
                            item.admin_id = request.admin_id;
                            item.flowdata = request.flowdata;
                        }

                        // 保存更改
                        int index = await _context.SaveChangesAsync(); // 返回受影响的行数
                        return Ok(new
                        {
                            code = 200,
                            message = "",
                            index = index
                        });
                    case "3"://删除
                        int deletedCount = await _context.process_flow
                         // 使用 Contains 匹配多个值（相当于 SQL 中的 IN 关键字）
                         .Where(c => request.deletelist.Contains(c.flow_code))
                         .ExecuteDeleteAsync();

                        return Ok(new
                        {
                            code = 200,
                            message = ""
                        });
                    default:
                        return Ok(new
                        {
                            code = 500,
                            message = "未读取到操作类型"
                        });
                }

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
        /// 配方写入
        /// </summary>
        /// <param name="request">请求体</param>
        /// <returns>返回分页数据和总条数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> writerecipe([FromBody] WriterecipeRequest request)
        {
            try
            {
                switch (request.type)
                {
                    case "1"://写入
                             // 先查询是否存在相同工序编号的数据
                        var existingProcess = await _context.recipe
                            .FirstOrDefaultAsync(p => p.formula_number == request.formula_number);

                        if (existingProcess != null)
                        {
                            return Ok(new
                            {
                                code = 500,
                                message = "配方编号已存在，无法再次添加",
                            });
                        }

                        var newModuleDataList = new List<Recipe>
                        {
                          new Recipe
                          {
                            formula_number = request.formula_number,
                            formula_name =request.formula_name,
                            admin_id =request.admin_id,
                            create_time = DateTime.Now,
                            formula_data = request.formula_data,
                            material_data = request.material_data
                          },
                        };
                        // 添加到数据库上下文
                        _context.recipe.AddRange(newModuleDataList);
                        // 保存到数据库
                        await _context.SaveChangesAsync();

                        return Ok(new
                        {
                            code = 200,
                            message = ""
                        });
                    case "2"://修改
                             // 先查询需要修改的数据
                        var itemsToUpdate = await _context.recipe
                            .Where(c => c.id == request.id)
                            .ToListAsync();
                        if (!itemsToUpdate.Any())
                        {
                            return Ok(new
                            {
                                code = 500,
                                message = "没有查询到需要修改的参数"
                            });// 没有需要更新的数据
                        }

                        // 执行修改操作
                        foreach (var item in itemsToUpdate)
                        {
                            item.formula_number = request.formula_number;
                            item.formula_name = request.formula_name;
                            item.admin_id = request.admin_id;
                            item.formula_data = request.formula_data;
                            item.material_data = request.material_data;
                        }

                        // 保存更改
                        int index = await _context.SaveChangesAsync(); // 返回受影响的行数
                        return Ok(new
                        {
                            code = 200,
                            message = "",
                            index = index
                        });
                    case "3"://删除
                        int deletedCount = await _context.recipe
                         // 使用 Contains 匹配多个值（相当于 SQL 中的 IN 关键字）
                         .Where(c => request.deletelist.Contains(c.formula_number))
                         .ExecuteDeleteAsync();
                        return Ok(new
                        {
                            code = 200,
                            message = ""
                        });
                    default:
                        return Ok(new
                        {
                            code = 500,
                            message = "未读取到操作类型"
                        });
                }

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
        /// 首件配方写入
        /// </summary>
        /// <param name="request">请求体</param>
        /// <returns>返回分页数据和总条数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> firstwriterecipe([FromBody] WriterecipeRequest request)
        {
            try
            {
                switch (request.type)
                {
                    case "1"://写入
                             // 先查询是否存在相同工序编号的数据
                        var existingProcess = await _context.first_piece
                            .FirstOrDefaultAsync(p => p.formula_number == request.formula_number);

                        if (existingProcess != null)
                        {
                            return Ok(new
                            {
                                code = 500,
                                message = "配方编号已存在，无法再次添加",
                            });
                        }

                        var newModuleDataList = new List<First_piece>
                        {
                          new First_piece
                          {
                            formula_number = request.formula_number,
                            formula_name =request.formula_name,
                            admin_id =request.admin_id,
                            create_time = DateTime.Now,
                            formula_data = request.formula_data,
                            material_data = request.material_data
                          },
                        };
                        // 添加到数据库上下文
                        _context.first_piece.AddRange(newModuleDataList);
                        // 保存到数据库
                        await _context.SaveChangesAsync();

                        return Ok(new
                        {
                            code = 200,
                            message = ""
                        });
                    case "2"://修改
                             // 先查询需要修改的数据
                        var itemsToUpdate = await _context.first_piece
                            .Where(c => c.id == request.id)
                            .ToListAsync();
                        if (!itemsToUpdate.Any())
                        {
                            return Ok(new
                            {
                                code = 500,
                                message = "没有查询到需要修改的参数"
                            });// 没有需要更新的数据
                        }

                        // 执行修改操作
                        foreach (var item in itemsToUpdate)
                        {
                            item.formula_number = request.formula_number;
                            item.formula_name = request.formula_name;
                            item.admin_id = request.admin_id;
                            item.formula_data = request.formula_data;
                            item.material_data = request.material_data;
                        }

                        // 保存更改
                        int index = await _context.SaveChangesAsync(); // 返回受影响的行数
                        return Ok(new
                        {
                            code = 200,
                            message = "",
                            index = index
                        });
                    case "3"://删除
                        int deletedCount = await _context.first_piece
                         // 使用 Contains 匹配多个值（相当于 SQL 中的 IN 关键字）
                         .Where(c => request.deletelist.Contains(c.formula_number))
                         .ExecuteDeleteAsync();
                        return Ok(new
                        {
                            code = 200,
                            message = ""
                        });
                    default:
                        return Ok(new
                        {
                            code = 500,
                            message = "未读取到操作类型"
                        });
                }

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
        /// 电芯出厂数据写入
        /// </summary>
        /// <param name="request">请求体</param>
        /// <returns>返回分页数据和总条数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> factorydatatwrite([FromBody] WriteFactorydataRequest request)
        {
            try
            {

                List<Cell_factory_data> newModuleDataList = new List<Cell_factory_data>();
                foreach (var item in request.datalist)
                {
                    newModuleDataList.Add(new Cell_factory_data
                    {
                        code = item.codeName,
                        gears = item.code_type,
                        capacity = item.capacity,
                        voltage = item.voltage,
                        resistance = item.resistance,
                        test_time = item.test_time,
                        manufacturers = item.vendor,
                    });
                }
                // 添加到数据库上下文
                _context.cell_factory_data.AddRange(newModuleDataList.Count < 1 ? new List<Cell_factory_data>() : newModuleDataList);
                // 保存到数据库
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    code = 200,
                    message = ""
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
        /// 首件配置
        /// </summary>
        /// <param name="request">请求体</param>
        /// <returns>返回分页数据和总条数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> writfirstpiece([FromBody] WritefirstpieceRequest request)
        {
            try
            {
                switch (request.type)
                {
                    case "1"://写入
                             // 先查询是否存在相同工序编号的数据
                        var existingProcess = await _context.first_piece
                            .FirstOrDefaultAsync(p => p.formula_number == request.formula_number);

                        if (existingProcess != null)
                        {
                            return Ok(new
                            {
                                code = 500,
                                message = "配方编号已存在，无法再次添加",
                            });
                        }

                        var newModuleDataList = new List<First_piece>
                        {
                          new First_piece
                          {
                            formula_number = request.formula_number,
                            formula_name =request.formula_name,
                            admin_id =request.admin_id,
                            create_time = DateTime.Now,
                            formula_data = request.formula_data,
                            material_data = request.material_data,
                            manual_data = request.manual_data
                          },
                        };
                        // 添加到数据库上下文
                        _context.first_piece.AddRange(newModuleDataList);
                        // 保存到数据库
                        await _context.SaveChangesAsync();

                        return Ok(new
                        {
                            code = 200,
                            message = ""
                        });
                    case "2"://修改
                             // 先查询需要修改的数据
                        var itemsToUpdate = await _context.first_piece
                            .Where(c => c.id == request.id)
                            .ToListAsync();
                        if (!itemsToUpdate.Any())
                        {
                            return Ok(new
                            {
                                code = 500,
                                message = "没有查询到需要修改的参数"
                            });// 没有需要更新的数据
                        }

                        // 执行修改操作
                        foreach (var item in itemsToUpdate)
                        {
                            item.formula_number = request.formula_number;
                            item.formula_name = request.formula_name;
                            item.admin_id = request.admin_id;
                            item.formula_data = request.formula_data;
                            item.material_data = request.material_data;
                            item.manual_data = request.manual_data;
                        }

                        // 保存更改
                        int index = await _context.SaveChangesAsync(); // 返回受影响的行数
                        return Ok(new
                        {
                            code = 200,
                            message = "",
                            index = index
                        });
                    case "3"://删除
                        int deletedCount = await _context.first_piece
                         // 使用 Contains 匹配多个值（相当于 SQL 中的 IN 关键字）
                         .Where(c => request.deletelist.Contains(c.formula_number))
                         .ExecuteDeleteAsync();
                        return Ok(new
                        {
                            code = 200,
                            message = ""
                        });
                    default:
                        return Ok(new
                        {
                            code = 500,
                            message = "未读取到操作类型"
                        });
                }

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
        /// 工单写入
        /// </summary>
        /// <param name="request">写入工单</param>
        /// <returns>返回分页数据和总条数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> writework([FromBody] WriteworkRequest request)
        {
            try
            {
                switch (request.type)
                {
                    case "1"://写入
                             // 先查询是否存在相同工序编号的数据
                        var existingProcess = await _context.work_order_info
                            .FirstOrDefaultAsync(p => p.order_code == request.order_code);

                        if (existingProcess != null)
                        {
                            return Ok(new
                            {
                                code = 500,
                                message = "工单编号已存在，无法再次添加",
                            });
                        }

                        //判断是否是进行中选项
                        if (request.status == 2)
                        {
                            // 先查询是否存在相同工序编号的数据
                            var existingProcess2 = await _context.work_order_info
                                .FirstOrDefaultAsync(p => p.work_type == request.work_type && p.status == 2);

                            if (existingProcess2 != null)
                            {
                                return Ok(new
                                {
                                    code = 500,
                                    message = "同类型只能有一个进行中的工单",
                                });
                            }

                        }


                        var newModuleDataList = new List<Work_order_info>
                        {
                          new Work_order_info
                          {
                            admin_id = request.admin_id,
                            work_type =request.work_type,
                            start_time = Convert.ToDateTime(request.start_time),
                            create_time = DateTime.Now,
                            customerName = request.customerName,
                            end_time = Convert.ToDateTime(request.end_time),
                            status =request.status,
                            order_details =request.order_details,
                            order_code = request.order_code,
                            order_name = request.order_name,
                            process_route = request.process_route,
                            birth_number =request.birth_number,
                            reality_number =0,
                            recipe = request.recipe,
                            productName = request.productName,
                            productCode = request.productCode,
                            firstrecipe = request.firstrecipe
                          },
                        };
                        // 添加到数据库上下文
                        _context.work_order_info.AddRange(newModuleDataList);
                        // 保存到数据库
                        await _context.SaveChangesAsync();

                        return Ok(new
                        {
                            code = 200,
                            message = ""
                        });
                    case "2"://修改
                             // 先查询需要修改的数据
                        var itemsToUpdate = await _context.work_order_info
                            .Where(c => c.id == request.id)
                            .ToListAsync();
                        if (!itemsToUpdate.Any())
                        {
                            return Ok(new
                            {
                                code = 500,
                                message = "没有查询到需要修改的参数"
                            });// 没有需要更新的数据
                        }

                        // 执行修改操作
                        foreach (var item in itemsToUpdate)
                        {
                            item.work_type = request.work_type;
                            item.customerName = request.customerName;
                            item.status = request.status;
                            item.order_details = request.order_details;
                            item.order_code = request.order_code;
                            item.order_name = request.order_name;
                            item.process_route = request.process_route;
                            item.birth_number = request.birth_number;
                            item.recipe = request.recipe;
                            item.productName = request.productName;
                            item.productCode = request.productCode;
                            item.firstrecipe = request.firstrecipe;
                        }

                        // 保存更改
                        int index = await _context.SaveChangesAsync(); // 返回受影响的行数
                        return Ok(new
                        {
                            code = 200,
                            message = "",
                            index = index
                        });
                    case "3"://删除
                        int deletedCount = await _context.work_order_info
                         // 使用 Contains 匹配多个值（相当于 SQL 中的 IN 关键字）
                         .Where(c => request.deletelist.Contains(c.order_code))
                         .ExecuteDeleteAsync();
                        return Ok(new
                        {
                            code = 200,
                            message = ""
                        });
                    default:
                        return Ok(new
                        {
                            code = 500,
                            message = "未读取到操作类型"
                        });
                }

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
        /// BOM写入
        /// </summary>
        /// <param name="request">写入工单</param>
        /// <returns>返回分页数据和总条数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> writebom([FromBody] WritebomRequest request)
        {
            try
            {
                switch (request.type)
                {
                    case "1"://写入
                             // 先查询是否存在相同工序编号的数据
                        var existingProcess = await _context.bom_info
                            .FirstOrDefaultAsync(p => p.materialCode == request.materialCode);

                        if (existingProcess != null)
                        {
                            return Ok(new
                            {
                                code = 500,
                                message = "BOM编号已存在，无法再次添加",
                            });
                        }

                        var newModuleDataList = new List<Bom_info>
                        {
                          new Bom_info
                          {
                            materialName = request.materialName,
                            materialCode =request.materialCode,
                            create_time = DateTime.Now,
                            rule = request.rule,
                            Uint = request.Uint,
                            number =request.number,
                            materialtype=request.materialtype,
                          },
                        };
                        // 添加到数据库上下文
                        _context.bom_info.AddRange(newModuleDataList);
                        // 保存到数据库
                        await _context.SaveChangesAsync();

                        return Ok(new
                        {
                            code = 200,
                            message = ""
                        });
                    case "2"://修改
                             // 先查询需要修改的数据
                        var itemsToUpdate = await _context.bom_info
                            .Where(c => c.id == request.id)
                            .ToListAsync();
                        if (!itemsToUpdate.Any())
                        {
                            return Ok(new
                            {
                                code = 500,
                                message = "没有查询到需要修改的参数"
                            });// 没有需要更新的数据
                        }

                        // 执行修改操作
                        foreach (var item in itemsToUpdate)
                        {
                            item.materialName = request.materialName;
                            item.materialCode = request.materialCode;
                            item.rule = request.rule;
                            item.Uint = request.Uint;
                            item.number = request.number;
                            item.materialtype = request.materialtype;
                        }

                        // 保存更改
                        int index = await _context.SaveChangesAsync(); // 返回受影响的行数
                        return Ok(new
                        {
                            code = 200,
                            message = "",
                            index = index
                        });
                    case "3"://删除
                        int deletedCount = await _context.bom_info
                         // 使用 Contains 匹配多个值（相当于 SQL 中的 IN 关键字）
                         .Where(c => request.deletelist.Contains(c.materialCode))
                         .ExecuteDeleteAsync();
                        return Ok(new
                        {
                            code = 200,
                            message = ""
                        });
                    default:
                        return Ok(new
                        {
                            code = 500,
                            message = "未读取到操作类型"
                        });
                }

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
        /// 用户表写入
        /// </summary>
        /// <param name="request">写入工单</param>
        /// <returns>返回分页数据和总条数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> writeuser([FromBody] WriteuserRequest request)
        {
            try
            {
                switch (request.type)
                {
                    case "1"://写入
                             // 先查询是否存在相同工序编号的数据
                        var existingProcess = await _context.user
                            .FirstOrDefaultAsync(p => p.user == request.user);

                        if (existingProcess != null)
                        {
                            return Ok(new
                            {
                                code = 500,
                                message = "账户已存在，无法再次添加",
                            });
                        }

                        var newModuleDataList = new List<User>
                        {
                          new User
                          {
                            user = request.user,
                            name =request.name,
                            create_time = DateTime.Now,
                            password = request.password,
                            token = request.jurisdiction=="admin"?"admin-accessToken":"editor-accessToken",
                            jurisdiction =request.jurisdiction,
                          },
                        };
                        // 添加到数据库上下文
                        _context.user.AddRange(newModuleDataList);
                        // 保存到数据库
                        await _context.SaveChangesAsync();

                        return Ok(new
                        {
                            code = 200,
                            message = ""
                        });
                    case "2"://修改
                             // 先查询需要修改的数据
                        var itemsToUpdate = await _context.user
                            .Where(c => c.id == request.id)
                            .ToListAsync();
                        if (!itemsToUpdate.Any())
                        {
                            return Ok(new
                            {
                                code = 500,
                                message = "没有查询到需要修改的参数"
                            });// 没有需要更新的数据
                        }

                        // 执行修改操作
                        foreach (var item in itemsToUpdate)
                        {
                            item.user = request.user;
                            item.name = request.name;
                            item.password = request.password;
                            item.token = request.jurisdiction == "admin" ? "admin-accessToken" : "editor-accessToken";
                            item.jurisdiction = request.jurisdiction;
                        }

                        // 保存更改
                        int index = await _context.SaveChangesAsync(); // 返回受影响的行数
                        return Ok(new
                        {
                            code = 200,
                            message = "",
                            index = index
                        });
                    case "3"://删除
                        int deletedCount = await _context.user
                         // 使用 Contains 匹配多个值（相当于 SQL 中的 IN 关键字）
                         .Where(c => request.deletelist.Contains(c.user))
                         .ExecuteDeleteAsync();
                        return Ok(new
                        {
                            code = 200,
                            message = ""
                        });
                    default:
                        return Ok(new
                        {
                            code = 500,
                            message = "未读取到操作类型"
                        });
                }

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
        /// 规则写入
        /// </summary>
        /// <param name="request">请求体</param>
        /// <response code="200">查询成功</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> writerule([FromBody] WriteruleRequest request)
        {
            try
            {
                switch (request.type)
                {
                    case "1"://写入
                             // 先查询是否存在相同工序编号的数据
                        var existingProcess = await _context.rule_management
                            .FirstOrDefaultAsync(p => p.Name == request.Name);

                        if (existingProcess != null)
                        {
                            return Ok(new
                            {
                                code = 500,
                                message = "规则已存在，无法再次添加",
                            });
                        }

                        var newModuleDataList = new List<Rule_management>
                        {
                          new Rule_management
                          {
                            Name = request.Name,
                            rule =request.rule,
                            create_time = DateTime.Now,
                          },
                        };
                        // 添加到数据库上下文
                        _context.rule_management.AddRange(newModuleDataList);
                        // 保存到数据库
                        await _context.SaveChangesAsync();


                        return Ok(new
                        {
                            code = 200,
                            message = ""
                        });
                    case "2"://修改
                             // 先查询需要修改的数据
                        var itemsToUpdate = await _context.rule_management
                            .Where(c => c.Name == request.Name)
                            .ToListAsync();
                        if (!itemsToUpdate.Any())
                        {
                            return Ok(new
                            {
                                code = 500,
                                message = "没有查询到需要修改的参数"
                            });// 没有需要更新的数据
                        }

                        // 执行修改操作
                        foreach (var item in itemsToUpdate)
                        {
                            item.Name = request.Name;
                            item.rule = request.rule;
                        }

                        // 保存更改
                        int index = await _context.SaveChangesAsync(); // 返回受影响的行数
                        return Ok(new
                        {
                            code = 200,
                            message = "",
                            index = index
                        });
                    case "3"://删除
                        int deletedCount = await _context.rule_management
                         // 使用 Contains 匹配多个值（相当于 SQL 中的 IN 关键字）
                         .Where(c => request.deletelist.Contains(c.Name))
                         .ExecuteDeleteAsync();

                        return Ok(new
                        {
                            code = 200,
                            message = ""
                        });
                    default:
                        return Ok(new
                        {
                            code = 500,
                            message = "未读取到操作类型"
                        });
                }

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
        /// 参数值修改
        /// </summary>
        /// <param name="request">请求体</param>
        /// <response code="200">查询成功</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> Value_modification([FromBody] WriteValue_modificationRequest request)
        {
            try
            {
                // 先查询需要修改的数据
                var itemsToUpdate = await _context.stopover_data_table
                    .Where(c => c.id == request.id)
                    .ToListAsync();
                if (!itemsToUpdate.Any())
                {
                    return Ok(new
                    {
                        code = 500,
                        message = "没有查询到需要修改的参数"
                    });// 没有需要更新的数据
                }

                // 执行修改操作
                foreach (var item in itemsToUpdate)
                {
                    item.parameter_value = request.Value;
                }

                // 保存更改
                int index = await _context.SaveChangesAsync(); // 返回受影响的行数
                return Ok(new
                {
                    code = 200,
                    message = "",
                    index = index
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
        /// 物料解绑
        /// </summary>
        /// <param name="request">写入工单</param>
        /// <returns>返回分页数据和总条数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> Materialunbinding([FromBody] MaterialunbindingRequest request)
        {
            try
            {
                int deletedCount = await _context.individual_materials
                           .Where(c => c.materialSn == request.materialSn && c.SNcode == request.SNcode)
                           .ExecuteDeleteAsync();
                return Ok(new
                {
                    code = 200,
                    message = ""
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
        /// 托盘解绑
        /// </summary>
        /// <param name="request">写入工单</param>
        /// <returns>返回分页数据和总条数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> Unbindingofthetray([FromBody] UnbindingofthetrayRequest request)
        {
            try
            {
                int deletedCount = await _context.pallet_binding
                           .Where(c => c.code == request.SNcode && c.traycode == request.traycode)
                           .ExecuteDeleteAsync();
                return Ok(new
                {
                    code = 200,
                    message = ""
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
        /// 产品状态设置
        /// </summary>
        /// <param name="request">写入工单</param>
        /// <returns>返回分页数据和总条数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> StatusSettings([FromBody] StatusSettingsRequest request)
        {
            try
            {
                // 先查询需要修改的数据
                var itemsToUpdate = await _context.birthProcessInfo
                    .Where(c => c.code == request.SNcode)
                    .ToListAsync();
                if (!itemsToUpdate.Any())
                {
                    return Ok(new
                    {
                        code = 500,
                        message = "没有查询到需要修改的参数"
                    });// 没有需要更新的数据
                }

                if (request.Status == 1)
                {
                    // 1. 先获取目标工位 的排序值
                    var targetSortOrder = await _context.process_info
                        .Where(p => p.wk_cd == itemsToUpdate[0].station_number)
                        .Select(p => p.sort_order)
                        .FirstOrDefaultAsync();

                    // 2. 查询排序值小于目标值的最大值所在的行，即为上一行
                    var previousRow = await _context.process_info
                        .Where(p => p.sort_order < targetSortOrder)
                        .OrderByDescending(p => p.sort_order)
                        .FirstOrDefaultAsync();
                    // 执行修改操作
                    foreach (var item in itemsToUpdate)
                    {
                        item.status = request.Status;
                    }

                    switch (itemsToUpdate[0].code_type)
                    {
                        case "cell":
                            await _context.cell_data
                          .Where(c => c.code == request.SNcode && c.station_code == itemsToUpdate[0].station_number)
                          .ExecuteDeleteAsync();
                            break;
                        case "model":
                            await _context.module_data
                        .Where(c => c.code == request.SNcode && c.station_code == itemsToUpdate[0].station_number)
                          .ExecuteDeleteAsync();
                            break;
                        case "pack":
                            await _context.pack_data
                          .Where(c => c.code == request.SNcode && c.station_code == itemsToUpdate[0].station_number)
                          .ExecuteDeleteAsync();
                            break;
                        case "subordinate":
                            await _context.subordinate
                          .Where(c => c.code == request.SNcode && c.station_code == itemsToUpdate[0].station_number)
                          .ExecuteDeleteAsync();
                            break;
                        case "subordinate2":
                            await _context.subordinate2
                          .Where(c => c.code == request.SNcode && c.station_code == itemsToUpdate[0].station_number)
                          .ExecuteDeleteAsync();
                            break;
                        case "subordinate3":
                            await _context.subordinate3
                          .Where(c => c.code == request.SNcode && c.station_code == itemsToUpdate[0].station_number)
                          .ExecuteDeleteAsync();
                            break;
                    }
                    foreach (var item in itemsToUpdate)   //将工序改到当前工序的上一站
                    {
                        item.station_number = previousRow.wk_cd;
                        item.station_name = previousRow.wk_nm;
                    }
                    // 保存更改
                    await _context.SaveChangesAsync(); // 返回受影响的行数
                    return Ok(new
                    {
                        code = 200,
                        message = "",
                    });
                }
                else if (request.Status == 2)
                {

                    if (itemsToUpdate[0].status == 3)
                        return BadRequest(new { code = 400, message = $"产品【{request.SNcode}】NG锁定，请在MES端操作解锁" });
                    if (itemsToUpdate[0].status == 4)
                        return BadRequest(new { code = 400, message = $"产品【{request.SNcode}】已完成无法再次过站" });

                    // 获取工单列表
                    var workItems = await _context.work_order_info
                        .Where(c => c.work_type == itemsToUpdate[0].code_type && c.status == 2)
                        .ToListAsync();

                    if (!workItems.Any())
                    {
                        return NotFound(new { code = 400, message = "未找到符合条件的工单信息" });
                    }

                    // 获取配方列表
                    var recipeItems = await _context.recipe
                        .Where(c => c.formula_number == workItems[0].recipe)
                        .ToListAsync();
                    if (!recipeItems.Any())
                    {
                        return NotFound(new { code = 400, message = "未找到符合条件的配方信息" });
                    }

                    // 获取工艺流程
                    var flowItems = await _context.process_flow
                        .Where(c => c.flow_code == workItems[0].process_route)
                        .ToListAsync();
                    if (!flowItems.Any())
                    {
                        return NotFound(new { code = 400, message = "未找到符合条件的工艺流程信息" });
                    }

                    bool Tbool = false;
                    bool Abool = false;// 判断是否是最后一个工序
                    JArray jArray1 = JArray.Parse(recipeItems[0].formula_data);//这里面是一个配方里面的参数
                    JArray jArraymaterial = JArray.Parse(recipeItems[0].material_data);//这里面是一个配方里面的物料
                    JArray TestArray = new JArray();
                    JObject keyValuePairs2 = null;
                    JArray jArray2 = JArray.Parse(flowItems[0].flowdata ?? "[]");//找到对应的工序流程数据

                    foreach (var item in jArray2)
                    {
                        if (item["Process"].ToString() == itemsToUpdate[0].station_name)
                        {
                            keyValuePairs2 = JObject.Parse(item.ToString());
                            Tbool = true;
                            break;
                        }
                    }
                    if (!Tbool)
                        return NotFound(new { code = 400, message = $"在mes工艺流程中未找到设备编号【{itemsToUpdate[0].station_name}】" });

                    JObject keyValuePairs3 = null;
                    foreach (var item in jArray2)
                    {
                        if (request.ProcessName == item["Process"].ToString())
                        {
                            if (int.Parse(item["Order"].ToString()) < int.Parse(keyValuePairs2["Order"].ToString()))
                                return NotFound(new { code = 400, message = $"强制过站不能前执行" });
                        }

                        //判断是在进行中还是已经完成当前工序了
                        if (itemsToUpdate[0].status == 1 || itemsToUpdate[0].status == 0)
                        {
                            int index = jArray2.IndexOf(item) + 1;
                            if (int.Parse(item["Order"].ToString()) == int.Parse(keyValuePairs2["Order"].ToString()) && (item["Status"].ToString() == "1") && (index != jArray2.Count))//判断下一个工序，是否已启用，没启用的话直接跳过
                            {
                                keyValuePairs3 = JObject.Parse(item.ToString());
                                Abool = true;
                                break;
                            }
                        }
                        else if (itemsToUpdate[0].status == 2)
                        {
                            int index = jArray2.IndexOf(item) + 1;
                            if (int.Parse(item["Order"].ToString()) > int.Parse(keyValuePairs2["Order"].ToString()) && (item["Status"].ToString() == "1") && (index != jArray2.Count))//判断下一个工序，是否已启用，没启用的话直接跳过
                            {
                                keyValuePairs3 = JObject.Parse(item.ToString());
                                Abool = true;
                                break;
                            }
                        }


                    }

                    // 筛选出selecting_processes为"OCV测试"的元素，并创建新的JArray
                    TestArray = new JArray(
                       jArray1.Where(item =>
                           item["selecting_processes"] != null &&
                           item["selecting_processes"].ToString() == itemsToUpdate[0].station_name
                       )
                   );

                    DateTime enddateTime = DateTime.Now;//结束时间
                    switch (itemsToUpdate[0].code_type)//判断类型
                    {
                        case "cell":
                            // 获取产品数据列表
                            var celldataTabl = await _context.cell_data
                                .Where(c => c.station_code == request.ProcessCode && c.code == request.SNcode)
                                .ToListAsync();

                            if (!celldataTabl.Any())
                            {
                                var newModuleDataList1 = new List<Cell_data>
                                        {
                                           new Cell_data
                                           {
                                              station_name =request.ProcessName,
                                              station_code =request.ProcessCode,
                                              process_status = 0,
                                              work_order_id = itemsToUpdate[0].work_order,
                                              code =itemsToUpdate[0].code,
                                              start_time = enddateTime,
                                              is_repair =0,
                                              //repair_time = request.process_route,
                                           },
                                         };
                                // 添加到数据库上下文
                                _context.cell_data.AddRange(newModuleDataList1);
                                // 保存到数据库
                                await _context.SaveChangesAsync();
                            }
                            // 直接通过code列定位并更新数据，不先查询到内存
                            if (!Abool)
                            {

                                await _context.birthProcessInfo
                               .Where(c => c.code == itemsToUpdate[0].code)
                               .ExecuteUpdateAsync(setters => setters
                                   .SetProperty(item => item.status, 4)
                                   .SetProperty(item => item.end_time, enddateTime)
                                           .SetProperty(item => item.is_repair, 2)
                                   .SetProperty(item => item.craft_code, flowItems[0].flow_code)
                                       .SetProperty(item => item.station_number, request.ProcessCode)
                                   .SetProperty(item => item.station_name, request.ProcessName));//已完成标识写入


                                // 直接通过code列定位并更新数据，不先查询到内存
                                await _context.cell_data
                                     .Where(c => c.code == itemsToUpdate[0].code && c.station_code == request.ProcessCode)
                                     .ExecuteUpdateAsync(setters => setters
                                          .SetProperty(item => item.process_status, 1)
                                           .SetProperty(item => item.end_time, enddateTime));//OK标识写入
                            }
                            else
                            {
                                var processItemscx = await _context.process_info.Where(c => c.wk_nm == keyValuePairs3["Process"].ToString()).ToListAsync();
                                await _context.birthProcessInfo
                                .Where(c => c.code == itemsToUpdate[0].code)
                                .ExecuteUpdateAsync(setters => setters
                                .SetProperty(item => item.is_repair, 2)
                                 .SetProperty(item => item.status, 2)
                                .SetProperty(item => item.craft_code, flowItems[0].flow_code)
                                .SetProperty(item => item.station_number, processItemscx[0].wk_cd)
                                .SetProperty(item => item.station_name, processItemscx[0].wk_nm)
                               );


                                // 直接通过code列定位并更新数据，不先查询到内存
                                await _context.cell_data
                                     .Where(c => c.code == itemsToUpdate[0].code && c.station_code == itemsToUpdate[0].station_number)
                                     .ExecuteUpdateAsync(setters => setters
                                          .SetProperty(item => item.process_status, 1)
                                           .SetProperty(item => item.end_time, enddateTime));//OK标识写入
                            }

                            return Ok(new
                            {
                                code = 200,
                                message = "",
                            });
                        case "model":

                            // 获取产品数据列表
                            var modeldataTabl = await _context.module_data
                                .Where(c => c.station_code == request.ProcessCode && c.code == request.SNcode)
                                .ToListAsync();

                            if (!modeldataTabl.Any())
                            {
                                var newModuleDataList1 = new List<Module_data>
                                        {
                                           new Module_data
                                           {
                                              station_name =request.ProcessName,
                                              station_code =request.ProcessCode,
                                              process_status = 0,
                                              work_order_id = itemsToUpdate[0].work_order,
                                              code =itemsToUpdate[0].code,
                                              start_time = enddateTime,
                                              is_repair =0,
                                              //repair_time = request.process_route,
                                           },
                                         };
                                // 添加到数据库上下文
                                _context.module_data.AddRange(newModuleDataList1);
                                // 保存到数据库
                                await _context.SaveChangesAsync();
                            }
                            // 直接通过code列定位并更新数据，不先查询到内存
                            if (!Abool)
                            {

                                await _context.birthProcessInfo
                               .Where(c => c.code == itemsToUpdate[0].code)
                               .ExecuteUpdateAsync(setters => setters
                                   .SetProperty(item => item.status, 4)
                                   .SetProperty(item => item.end_time, enddateTime)
                                           .SetProperty(item => item.is_repair, 2)
                                   .SetProperty(item => item.craft_code, flowItems[0].flow_code)
                                       .SetProperty(item => item.station_number, request.ProcessCode)
                                   .SetProperty(item => item.station_name, request.ProcessName));//已完成标识写入


                                // 直接通过code列定位并更新数据，不先查询到内存
                                await _context.module_data
                                     .Where(c => c.code == itemsToUpdate[0].code && c.station_code == request.ProcessCode)
                                     .ExecuteUpdateAsync(setters => setters
                                          .SetProperty(item => item.process_status, 1)
                                           .SetProperty(item => item.end_time, enddateTime));//OK标识写入
                            }
                            else
                            {
                                var processItemscx = await _context.process_info.Where(c => c.wk_nm == keyValuePairs3["Process"].ToString()).ToListAsync();
                                await _context.birthProcessInfo
                                .Where(c => c.code == itemsToUpdate[0].code)
                                .ExecuteUpdateAsync(setters => setters
                                .SetProperty(item => item.is_repair, 2)
                                 .SetProperty(item => item.status, 2)
                                .SetProperty(item => item.craft_code, flowItems[0].flow_code)
                                .SetProperty(item => item.station_number, processItemscx[0].wk_cd)
                                .SetProperty(item => item.station_name, processItemscx[0].wk_nm)
                               );


                                // 直接通过code列定位并更新数据，不先查询到内存
                                await _context.module_data
                                     .Where(c => c.code == itemsToUpdate[0].code && c.station_code == itemsToUpdate[0].station_number)
                                     .ExecuteUpdateAsync(setters => setters
                                          .SetProperty(item => item.process_status, 1)
                                           .SetProperty(item => item.end_time, enddateTime));//OK标识写入
                            }

                            return Ok(new
                            {
                                code = 200,
                                message = "",
                            });
                        case "pack":

                            // 获取产品数据列表
                            var packdataTabl = await _context.pack_data
                                .Where(c => c.station_code == request.ProcessCode && c.code == request.SNcode)
                                .ToListAsync();

                            if (!packdataTabl.Any())
                            {
                                var newModuleDataList1 = new List<Pack_data>
                                        {
                                           new Pack_data
                                           {
                                              station_name =request.ProcessName,
                                              station_code =request.ProcessCode,
                                              process_status = 0,
                                              work_order_id = itemsToUpdate[0].work_order,
                                              code =itemsToUpdate[0].code,
                                              start_time = enddateTime,
                                              is_repair =0,
                                              //repair_time = request.process_route,
                                           },
                                         };
                                // 添加到数据库上下文
                                _context.pack_data.AddRange(newModuleDataList1);
                                // 保存到数据库
                                await _context.SaveChangesAsync();
                            }
                            // 直接通过code列定位并更新数据，不先查询到内存
                            if (!Abool)
                            {

                                await _context.birthProcessInfo
                               .Where(c => c.code == itemsToUpdate[0].code)
                               .ExecuteUpdateAsync(setters => setters
                                   .SetProperty(item => item.status, 4)
                                   .SetProperty(item => item.end_time, enddateTime)
                                           .SetProperty(item => item.is_repair, 2)
                                   .SetProperty(item => item.craft_code, flowItems[0].flow_code)
                                       .SetProperty(item => item.station_number, request.ProcessCode)
                                   .SetProperty(item => item.station_name, request.ProcessName));//已完成标识写入


                                // 直接通过code列定位并更新数据，不先查询到内存
                                await _context.pack_data
                                     .Where(c => c.code == itemsToUpdate[0].code && c.station_code == request.ProcessCode)
                                     .ExecuteUpdateAsync(setters => setters
                                          .SetProperty(item => item.process_status, 1)
                                           .SetProperty(item => item.end_time, enddateTime));//OK标识写入
                            }
                            else
                            {
                                var processItemscx = await _context.process_info.Where(c => c.wk_nm == keyValuePairs3["Process"].ToString()).ToListAsync();
                                await _context.birthProcessInfo
                                .Where(c => c.code == itemsToUpdate[0].code)
                                .ExecuteUpdateAsync(setters => setters
                                .SetProperty(item => item.is_repair, 2)
                                 .SetProperty(item => item.status, 2)
                                .SetProperty(item => item.craft_code, flowItems[0].flow_code)
                                .SetProperty(item => item.station_number, processItemscx[0].wk_cd)
                                .SetProperty(item => item.station_name, processItemscx[0].wk_nm)
                               );


                                // 直接通过code列定位并更新数据，不先查询到内存
                                await _context.pack_data
                                     .Where(c => c.code == itemsToUpdate[0].code && c.station_code == itemsToUpdate[0].station_number)
                                     .ExecuteUpdateAsync(setters => setters
                                          .SetProperty(item => item.process_status, 1)
                                           .SetProperty(item => item.end_time, enddateTime));//OK标识写入
                            }

                            return Ok(new
                            {
                                code = 200,
                                message = "",
                            });
                        case "subordinate":

                            // 获取产品数据列表
                            var subdataTabl = await _context.subordinate
                                .Where(c => c.station_code == request.ProcessCode && c.code == request.SNcode)
                                .ToListAsync();

                            if (!subdataTabl.Any())
                            {
                                var newModuleDataList1 = new List<Subordinate>
                                        {
                                           new Subordinate
                                           {
                                              station_name =request.ProcessName,
                                              station_code =request.ProcessCode,
                                              process_status = 0,
                                              work_order_id = itemsToUpdate[0].work_order,
                                              code =itemsToUpdate[0].code,
                                              start_time = enddateTime,
                                              is_repair =0,
                                              //repair_time = request.process_route,
                                           },
                                         };
                                // 添加到数据库上下文
                                _context.subordinate.AddRange(newModuleDataList1);
                                // 保存到数据库
                                await _context.SaveChangesAsync();
                            }
                            // 直接通过code列定位并更新数据，不先查询到内存
                            if (!Abool)
                            {

                                await _context.birthProcessInfo
                               .Where(c => c.code == itemsToUpdate[0].code)
                               .ExecuteUpdateAsync(setters => setters
                                   .SetProperty(item => item.status, 4)
                                   .SetProperty(item => item.end_time, enddateTime)
                                           .SetProperty(item => item.is_repair, 2)
                                   .SetProperty(item => item.craft_code, flowItems[0].flow_code)
                                       .SetProperty(item => item.station_number, request.ProcessCode)
                                   .SetProperty(item => item.station_name, request.ProcessName));//已完成标识写入


                                // 直接通过code列定位并更新数据，不先查询到内存
                                await _context.subordinate
                                     .Where(c => c.code == itemsToUpdate[0].code && c.station_code == request.ProcessCode)
                                     .ExecuteUpdateAsync(setters => setters
                                          .SetProperty(item => item.process_status, 1)
                                           .SetProperty(item => item.end_time, enddateTime));//OK标识写入
                            }
                            else
                            {
                                var processItemscx = await _context.process_info.Where(c => c.wk_nm == keyValuePairs3["Process"].ToString()).ToListAsync();
                                await _context.birthProcessInfo
                                .Where(c => c.code == itemsToUpdate[0].code)
                                .ExecuteUpdateAsync(setters => setters
                                .SetProperty(item => item.is_repair, 2)
                                 .SetProperty(item => item.status, 2)
                                .SetProperty(item => item.craft_code, flowItems[0].flow_code)
                                .SetProperty(item => item.station_number, processItemscx[0].wk_cd)
                                .SetProperty(item => item.station_name, processItemscx[0].wk_nm)
                               );


                                // 直接通过code列定位并更新数据，不先查询到内存
                                await _context.subordinate
                                     .Where(c => c.code == itemsToUpdate[0].code && c.station_code == itemsToUpdate[0].station_number)
                                     .ExecuteUpdateAsync(setters => setters
                                          .SetProperty(item => item.process_status, 1)
                                           .SetProperty(item => item.end_time, enddateTime));//OK标识写入
                            }

                            return Ok(new
                            {
                                code = 200,
                                message = "",
                            });
                        case "subordinate2":

                            // 获取产品数据列表
                            var subdataTabl2 = await _context.subordinate2
                                .Where(c => c.station_code == request.ProcessCode && c.code == request.SNcode)
                                .ToListAsync();

                            if (!subdataTabl2.Any())
                            {
                                var newModuleDataList1 = new List<Subordinate2>
                                        {
                                           new Subordinate2
                                           {
                                              station_name =request.ProcessName,
                                              station_code =request.ProcessCode,
                                              process_status = 0,
                                              work_order_id = itemsToUpdate[0].work_order,
                                              code =itemsToUpdate[0].code,
                                              start_time = enddateTime,
                                              is_repair =0,
                                              //repair_time = request.process_route,
                                           },
                                         };
                                // 添加到数据库上下文
                                _context.subordinate2.AddRange(newModuleDataList1);
                                // 保存到数据库
                                await _context.SaveChangesAsync();
                            }
                            // 直接通过code列定位并更新数据，不先查询到内存
                            if (!Abool)
                            {

                                await _context.birthProcessInfo
                               .Where(c => c.code == itemsToUpdate[0].code)
                               .ExecuteUpdateAsync(setters => setters
                                   .SetProperty(item => item.status, 4)
                                   .SetProperty(item => item.end_time, enddateTime)
                                           .SetProperty(item => item.is_repair, 2)
                                   .SetProperty(item => item.craft_code, flowItems[0].flow_code)
                                       .SetProperty(item => item.station_number, request.ProcessCode)
                                   .SetProperty(item => item.station_name, request.ProcessName));//已完成标识写入


                                // 直接通过code列定位并更新数据，不先查询到内存
                                await _context.subordinate2
                                     .Where(c => c.code == itemsToUpdate[0].code && c.station_code == request.ProcessCode)
                                     .ExecuteUpdateAsync(setters => setters
                                          .SetProperty(item => item.process_status, 1)
                                           .SetProperty(item => item.end_time, enddateTime));//OK标识写入
                            }
                            else
                            {
                                var processItemscx = await _context.process_info.Where(c => c.wk_nm == keyValuePairs3["Process"].ToString()).ToListAsync();
                                await _context.birthProcessInfo
                                .Where(c => c.code == itemsToUpdate[0].code)
                                .ExecuteUpdateAsync(setters => setters
                                .SetProperty(item => item.is_repair, 2)
                                 .SetProperty(item => item.status, 2)
                                .SetProperty(item => item.craft_code, flowItems[0].flow_code)
                                .SetProperty(item => item.station_number, processItemscx[0].wk_cd)
                                .SetProperty(item => item.station_name, processItemscx[0].wk_nm)
                               );


                                // 直接通过code列定位并更新数据，不先查询到内存
                                await _context.subordinate2
                                     .Where(c => c.code == itemsToUpdate[0].code && c.station_code == itemsToUpdate[0].station_number)
                                     .ExecuteUpdateAsync(setters => setters
                                          .SetProperty(item => item.process_status, 1)
                                           .SetProperty(item => item.end_time, enddateTime));//OK标识写入
                            }

                            return Ok(new
                            {
                                code = 200,
                                message = "",
                            });
                        case "subordinate3":

                            // 获取产品数据列表
                            var subdataTabl3 = await _context.subordinate3
                                .Where(c => c.station_code == request.ProcessCode && c.code == request.SNcode)
                                .ToListAsync();

                            if (!subdataTabl3.Any())
                            {
                                var newModuleDataList1 = new List<Subordinate3>
                                        {
                                           new Subordinate3
                                           {
                                              station_name =request.ProcessName,
                                              station_code =request.ProcessCode,
                                              process_status = 0,
                                              work_order_id = itemsToUpdate[0].work_order,
                                              code =itemsToUpdate[0].code,
                                              start_time = enddateTime,
                                              is_repair =0,
                                              //repair_time = request.process_route,
                                           },
                                         };
                                // 添加到数据库上下文
                                _context.subordinate3.AddRange(newModuleDataList1);
                                // 保存到数据库
                                await _context.SaveChangesAsync();
                            }
                            // 直接通过code列定位并更新数据，不先查询到内存
                            if (!Abool)
                            {

                                await _context.birthProcessInfo
                               .Where(c => c.code == itemsToUpdate[0].code)
                               .ExecuteUpdateAsync(setters => setters
                                   .SetProperty(item => item.status, 4)
                                   .SetProperty(item => item.end_time, enddateTime)
                                           .SetProperty(item => item.is_repair, 2)
                                   .SetProperty(item => item.craft_code, flowItems[0].flow_code)
                                       .SetProperty(item => item.station_number, request.ProcessCode)
                                   .SetProperty(item => item.station_name, request.ProcessName));//已完成标识写入


                                // 直接通过code列定位并更新数据，不先查询到内存
                                await _context.subordinate3
                                     .Where(c => c.code == itemsToUpdate[0].code && c.station_code == request.ProcessCode)
                                     .ExecuteUpdateAsync(setters => setters
                                          .SetProperty(item => item.process_status, 1)
                                           .SetProperty(item => item.end_time, enddateTime));//OK标识写入
                            }
                            else
                            {
                                var processItemscx = await _context.process_info.Where(c => c.wk_nm == keyValuePairs3["Process"].ToString()).ToListAsync();
                                await _context.birthProcessInfo
                                .Where(c => c.code == itemsToUpdate[0].code)
                                .ExecuteUpdateAsync(setters => setters
                                .SetProperty(item => item.is_repair, 2)
                                 .SetProperty(item => item.status, 2)
                                .SetProperty(item => item.craft_code, flowItems[0].flow_code)
                                .SetProperty(item => item.station_number, processItemscx[0].wk_cd)
                                .SetProperty(item => item.station_name, processItemscx[0].wk_nm)
                               );


                                // 直接通过code列定位并更新数据，不先查询到内存
                                await _context.subordinate3
                                     .Where(c => c.code == itemsToUpdate[0].code && c.station_code == itemsToUpdate[0].station_number)
                                     .ExecuteUpdateAsync(setters => setters
                                          .SetProperty(item => item.process_status, 1)
                                           .SetProperty(item => item.end_time, enddateTime));//OK标识写入
                            }

                            return Ok(new
                            {
                                code = 200,
                                message = "",
                            });
                        default:
                            return NotFound(new { code = 400, message = $"产品类型错误" });
                    }
                }
                else
                {
                    return NotFound(new { code = 400, message = $"操作类型错误" });
                }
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
        /// 条码配置表写入
        /// </summary>
        /// <param name="request">查询参数（包含code和type）</param>
        /// <returns>返回步骤列表、处理数据、当前步骤索引和总步骤数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="400">参数错误（code或type为空）</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> Barcodewriting([FromBody] BarcodewritingRequest request)
        {
            try
            {

                switch (request.operationtype)
                {

                    case "1": // 添加
                        var existingProcess = await _context.barcode_management
                            .FirstOrDefaultAsync(p => p.codeName == request.codeName);
                        if (existingProcess != null)
                        {
                            return Ok(new { code = 500, message = "名称已存在，无法再次添加" });
                        }

                        int maxSortOrder = await _context.process_info
                            .MaxAsync(p => (int?)p.sort_order) ?? 0; // 若表为空，默认0

                        var newProcess = new Barcode_management
                        {
                            codeName = request.codeName,
                            code_type = request.codetype,
                            code = request.code,
                        };

                        _context.barcode_management.Add(newProcess);
                        await _context.SaveChangesAsync();

                        return Ok(new { code = 200, message = "添加成功" });
                    case "2":// 修改
                             // 先查询需要修改的数据
                        var itemsToUpdate = await _context.barcode_management
                            .Where(c => c.id == request.id)
                            .ToListAsync();
                        if (!itemsToUpdate.Any())
                        {
                            return Ok(new
                            {
                                code = 500,
                                message = "没有查询到需要修改的参数"
                            });// 没有需要更新的数据
                        }

                        // 执行修改操作
                        foreach (var item in itemsToUpdate)
                        {
                            item.codeName = request.codeName;
                            item.code_type = request.codetype;
                            item.code = request.code;
                        }

                        // 保存更改
                        int index = await _context.SaveChangesAsync(); // 返回受影响的行数
                        return Ok(new
                        {
                            code = 200,
                            message = "",
                            index = index
                        });
                    case "3":// 删除
                        int deletedCount = await _context.barcode_management
                            // 使用 Contains 匹配多个值（相当于 SQL 中的 IN 关键字）
                            .Where(c => request.deletelist.Contains(c.code))
                            .ExecuteDeleteAsync();

                        return Ok(new
                        {
                            code = 200,
                            message = ""
                        });

                    default:
                        return Ok(new
                        {
                            code = 500,
                            message = "未读取到操作类型"
                        });
                }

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
    }
}
