using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.EMMA;
using DocumentFormat.OpenXml.Math;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using DocumentFormat.OpenXml.Office2016.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Asn1.Ocsp;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices.JavaScript;
using System.Text;
using System.Text.Json.Nodes;
using System.Timers;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Models.Input_parameter_structure;
using WebApplication1.Models.Interface;
using WebApplication1.Publicclass;
using WebApplication1.Services;
using Formatting = Newtonsoft.Json.Formatting; // 引入实体类命名空间

namespace WebApplication1.Controllers.Frontquery
{
    /// <summary>
    /// 客户端接口控制器
    /// </summary>
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class deviceToMesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogService _logService;

        public deviceToMesController(ApplicationDbContext context, ILogService logService)
        {
            _context = context;
            _logService = logService;
        }

        /// <summary>
        /// 获取工单信息
        /// </summary>
        /// <param name="request">查询参数（包含code和type）</param>
        /// <returns>返回步骤列表、处理数据、当前步骤索引和总步骤数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="400">参数错误（code或type为空）</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> getWorkOrder([FromBody] WorkorderRequest request)
        {
            // 初始化日志
            var log = _logService.InitLog("getWorkOrder", request, HttpContext);

            try
            {

                // 获取工序列表
                var processItems = await _context.process_info
                    .Where(c => c.wk_cd == request.deviceCode)
                    .ToListAsync();

                if (!processItems.Any())
                {//日志写入
                    await _logService.CompleteLogAsync(log, new { code = 400, message = $"未找到【{request.deviceCode}】在mes上的配置" });
                    return NotFound(new { code = 400, message = $"未找到【{request.deviceCode}】在mes上的配置" });
                }
                List<Work_order_info> workItems;
                if (!string.IsNullOrEmpty(request.workOrderCode))
                {
                    // 获取工单列表
                    workItems = await _context.work_order_info
                       .Where(c => c.work_type == processItems[0].process_type && c.order_code == request.workOrderCode)
                       .ToListAsync();

                    if (!workItems.Any())
                    {
                        //日志写入
                        await _logService.CompleteLogAsync(log, new { code = 400, message = "未找到符合条件的工单信息" });
                        return NotFound(new { code = 400, message = "未找到符合条件的工单信息" });
                    }
                }
                else
                {
                    // 获取工单列表
                    workItems = await _context.work_order_info
                       .Where(c => c.work_type == processItems[0].process_type && c.status == 2)
                       .ToListAsync();

                    if (!workItems.Any())
                    {
                        await _logService.CompleteLogAsync(log, new { code = 400, message = $"未找到正在进行中的工单信息" });
                        return NotFound(new { code = 400, message = "未找到正在进行中的工单信息" });
                    }
                }

                var res = new
                {
                    code = 200,
                    data = new
                    {
                        workOrderInfo = workItems[0]
                    },
                    message = "工单获取成功",
                    timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                };
                //日志写入
                await _logService.CompleteLogAsync(log, res);
                return Ok(res);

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
                //日志写入
                await _logService.CompleteLogAsync(log, new
                {
                    code = 500,
                    message = "处理失败：" + errorMessage,
                });
                return StatusCode(500, new
                {
                    code = 500,
                    message = "处理失败：" + errorMessage,
                    error = errorMessage  // 这里会显示具体原因，如字段超长、约束冲突等
                });
            }
        }

        /// <summary>
        /// 获取配方信息
        /// </summary>
        /// <param name="request">查询参数（包含code和type）</param>
        /// <returns>返回步骤列表、处理数据、当前步骤索引和总步骤数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="400">参数错误（code或type为空）</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> getRecipeInfo([FromBody] WorkorderRequest request)
        {
            // 初始化日志
            var log = _logService.InitLog("getRecipeInfo", request, HttpContext);

            try
            {

                // 获取工序列表
                var processItems = await _context.process_info
                    .Where(c => c.wk_cd == request.deviceCode)
                    .ToListAsync();

                if (!processItems.Any())
                {
                    //日志写入
                    await _logService.CompleteLogAsync(log, new { code = 400, message = $"未找到【{request.deviceCode}】在mes上的配置" });
                    return NotFound(new { code = 400, message = $"未找到【{request.deviceCode}】在mes上的配置" });
                }

                // 获取工单列表
                var workItems = await _context.work_order_info
                    .Where(c => c.work_type == processItems[0].process_type && c.status == 2)
                    .ToListAsync();

                if (!workItems.Any())
                {
                    //日志写入
                    await _logService.CompleteLogAsync(log, new { code = 400, message = "未找到符合条件的工单信息" });
                    return NotFound(new { code = 400, message = "未找到符合条件的工单信息" });
                }

                // 获取配方列表
                var recipeItems = await _context.recipe
                    .Where(c => c.formula_number == workItems[0].recipe)
                    .ToListAsync();
                if (!recipeItems.Any())
                {
                    //日志写入
                    await _logService.CompleteLogAsync(log, new { code = 400, message = "未找到符合条件的配方信息" });
                    return NotFound(new { code = 400, message = "未找到符合条件的配方信息" });
                }

                //格式化json数组
                JArray formulaDataArray = JArray.Parse(recipeItems[0].formula_data);
                JArray materialDataArray = JArray.Parse(recipeItems[0].material_data);
                var RecipeItems = new List<JObject>();
                var materialItems = new List<JObject>();

                // 遍历参数数组中的每个对象
                foreach (JObject item in formulaDataArray)
                {
                    // 安全获取selecting_processes字段值
                    string selectingProcesses = item["selecting_processes"]?.ToString() ?? string.Empty;

                    // 判断是否为同工序数据
                    if (selectingProcesses.Equals(processItems[0].wk_nm, StringComparison.OrdinalIgnoreCase))
                    {
                        RecipeItems.Add(item);
                    }
                }

                if (materialDataArray.Count > 0)
                {
                    // 获取物料列表
                    var BomItems = await _context.bom_info.ToListAsync();
                    if (!BomItems.Any())
                    {

                        //日志写入
                        await _logService.CompleteLogAsync(log, new { code = 400, message = "BOM未配置物料信息" });
                        return NotFound(new { code = 400, message = "BOM未配置物料信息" });
                    }
                    // 遍历物料数组中的每个对象
                    foreach (JObject itemp in materialDataArray)
                    {


                        // 安全获取selecting_processes字段值
                        string selectingProcesses = itemp["selecting_processes"]?.ToString() ?? string.Empty;

                        //获取物料列表
                        Bom_info? bomInfo = BomItems.FirstOrDefault(item => item.materialName == itemp["material"].ToString());
                        if (bomInfo == null)
                        {
                            //日志写入
                            await _logService.CompleteLogAsync(log, new { code = 400, message = $"物料：【{itemp["material"]}】未在mes上配置BOM表中存在" });
                            return BadRequest(new { code = 400, message = $"物料：【{itemp["material"]}】未在mes上配置BOM表中存在" });
                        }

                        itemp["materialCode"] = bomInfo.materialCode;//物料编码
                        // 判断是否为同工序数据
                        if (selectingProcesses.Equals(processItems[0].wk_nm, StringComparison.OrdinalIgnoreCase))
                        {
                            materialItems.Add(itemp);
                        }
                    }

                }
                //日志写入
                await _logService.CompleteLogAsync(log, new
                {
                    code = 200,
                    data = new
                    {
                        parameter = RecipeItems,
                        material = materialItems
                    },
                    message = "配方获取成功",
                    timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                });

                // 构造返回数据（使用更清晰的结构）
                return Ok(new
                {
                    code = 200,
                    data = new
                    {
                        parameter = RecipeItems,
                        material = materialItems
                    },
                    message = "配方获取成功",
                    timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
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
                //日志写入
                await _logService.CompleteLogAsync(log, new
                {
                    code = 500,
                    message = "处理失败：" + errorMessage,
                });
                return StatusCode(500, new
                {
                    code = 500,
                    message = "处理失败：" + errorMessage,
                    error = errorMessage  // 这里会显示具体原因，如字段超长、约束冲突等
                });
            }
        }

        /// <summary>
        /// 用户登录
        /// </summary>
        /// <param name="request">查询参数（包含code和type）</param>
        /// <returns>返回步骤列表、处理数据、当前步骤索引和总步骤数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="400">参数错误（code或type为空）</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> login([FromBody] loginRequest request)
        {
            // 初始化日志
            var log = _logService.InitLog("login", request, HttpContext);

            try
            {

                // 获取工序列表
                var processItems = await _context.user
                    .Where(c => c.user == request.userName)
                    .ToListAsync();

                if (!processItems.Any())
                {//日志写入
                    await _logService.CompleteLogAsync(log, new { code = 400, message = $"未找到账户【{request.userName}】在mes上的配置" });
                    return NotFound(new { code = 400, message = $"未找到账户【{request.userName}】在mes上的配置" });
                }

                if (processItems[0].user != request.userName)
                {//日志写入
                    await _logService.CompleteLogAsync(log, new { code = 400, message = $"帐户或密码不正确" });
                    return NotFound(new { code = 400, message = $"帐户或密码不正确" });
                }

                if (processItems[0].password != request.password)
                {//日志写入
                    await _logService.CompleteLogAsync(log, new { code = 400, message = $"帐户或密码不正确" });
                    return NotFound(new { code = 400, message = $"帐户或密码不正确" });
                }

                var res = new
                {
                    code = 200,
                    data = new
                    {
                        userName = processItems[0].user,
                        roles = processItems[0].jurisdiction,
                        nickName = processItems[0].name,
                    },
                    message = "登陆成功",
                    timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                };
                //日志写入
                await _logService.CompleteLogAsync(log, res);
                return Ok(res);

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
                //日志写入
                await _logService.CompleteLogAsync(log, new
                {
                    code = 500,
                    message = "处理失败：" + errorMessage,
                });
                return StatusCode(500, new
                {
                    code = 500,
                    message = "处理失败：" + errorMessage,
                    error = errorMessage  // 这里会显示具体原因，如字段超长、约束冲突等
                });
            }
        }

        /// <summary>
        /// 添加产品序列号
        /// </summary>
        /// <param name="request">查询参数（包含code和type）</param>
        /// <returns>返回步骤列表、处理数据、当前步骤索引和总步骤数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="400">参数错误（code或type为空）</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> addProductSn([FromBody] addProductSnRequest request)
        {
            // 初始化日志
            var log = _logService.InitLog("addProductSn", request, HttpContext);

            try
            {

                // 先查询是否存在相同的数据
                var existingProcess2 = await _context.birthProcessInfo
                    .FirstOrDefaultAsync(p => p.code == request.productSn);

                if (existingProcess2 != null)
                {
                    //日志写入
                    await _logService.CompleteLogAsync(log, new { code = 300, message = $"条码{request.productSn}，已存在！" });

                    return BadRequest(new { code = 300, message = $"条码{request.productSn}，已存在！" });
                }

                // 获取工序列表
                var processItems = await _context.process_info
                    .Where(c => c.wk_cd == request.deviceCode)
                    .ToListAsync();

                if (!processItems.Any())
                {
                    //日志写入
                    await _logService.CompleteLogAsync(log, new { code = 400, message = $"未找到【{request.deviceCode}】在mes上的配置" });
                    return NotFound(new { code = 400, message = $"未找到【{request.deviceCode}】在mes上的配置" });
                }

                // 获取工单列表
                var workItems = await _context.work_order_info
                    .Where(c => c.work_type == processItems[0].process_type && c.status == 2)
                    .ToListAsync();

                if (!workItems.Any())
                {
                    //日志写入
                    await _logService.CompleteLogAsync(log, new { code = 400, message = "未找到进行中的工单信息，或当前工单生产数量已达标" });
                    return NotFound(new { code = 400, message = "未找到进行中的工单信息，或当前工单生产数量已达标" });
                }

                // 获取配方列表
                var recipeItems = await _context.recipe
                    .Where(c => c.formula_number == workItems[0].recipe)
                    .ToListAsync();
                if (!recipeItems.Any())
                {
                    //日志写入
                    await _logService.CompleteLogAsync(log, new { code = 400, message = "未找到符合条件的配方信息" });
                    return NotFound(new { code = 400, message = "未找到符合条件的配方信息" });
                }


                // 执行修改操作
                foreach (var item in workItems)
                {
                    item.reality_number += 1;
                    item.status = item.reality_number == item.birth_number ? 3 : item.status;
                }

                var newModuleDataList = new List<BirthProcessInfo>
                        {
                          new BirthProcessInfo
                          {
                            code  = request.productSn,
                            code_type =workItems[0].work_type,
                            code_name = workItems[0].productName,
                            productCode = request.productCode,
                            work_order = workItems[0].order_code,
                            station_number = request.deviceCode,
                            station_name = processItems[0].wk_nm,
                            status  = 0
                          },
                        };
                // 添加到数据库上下文
                _context.birthProcessInfo.AddRange(newModuleDataList);
                // 保存到数据库
                await _context.SaveChangesAsync();

                //日志写入
                await _logService.CompleteLogAsync(log, new
                {
                    code = 200,
                    data = new { },
                    message = "添加产品序列号成功",
                    timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                });
                // 构造返回数据（使用更清晰的结构）
                return Ok(new
                {
                    code = 200,
                    data = new { },
                    message = "添加产品序列号成功",
                    timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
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
                //日志写入
                await _logService.CompleteLogAsync(log, new
                {
                    code = 500,
                    message = "处理失败：" + errorMessage,
                });
                return StatusCode(500, new
                {
                    code = 500,
                    message = "处理失败：" + errorMessage,
                    error = errorMessage  // 这里会显示具体原因，如字段超长、约束冲突等
                });
            }
        }

        /// <summary>
        /// 进站
        /// </summary>
        /// <param name="request">查询参数（包含code和type）</param>
        /// <returns>返回步骤列表、处理数据、当前步骤索引和总步骤数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="400">参数错误（code或type为空）</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> inbound([FromBody] inboundRequest request)
        {
            // 初始化日志
            var log = _logService.InitLog("inbound", request, HttpContext);

            try
            {
                // 获取工序列表
                var processItems = await _context.process_info
                    .Where(c => c.wk_cd == request.deviceCode)
                    .ToListAsync();

                if (!processItems.Any())
                {
                    //日志写入
                    await _logService.CompleteLogAsync(log, new { code = 400, message = $"未找到【{request.deviceCode}】在mes上的配置" });
                    return NotFound(new { code = 400, message = $"未找到【{request.deviceCode}】在mes上的配置" });
                }

                // 获取工单列表
                var workItems = await _context.work_order_info
                    .Where(c => c.work_type == processItems[0].process_type && c.status == 2)
                    .ToListAsync();

                if (!workItems.Any())
                {
                    //日志写入
                    await _logService.CompleteLogAsync(log, new { code = 400, message = "未找到符合条件的工单信息" });
                    return NotFound(new { code = 400, message = "未找到符合条件的工单信息" });
                }

                // 获取工艺流程
                var flowItems = await _context.process_flow
                    .Where(c => c.flow_code == workItems[0].process_route)
                    .ToListAsync();

                if (!flowItems.Any())
                {
                    //日志写入
                    await _logService.CompleteLogAsync(log, new { code = 400, message = "未找到符合条件的工艺流程信息" });
                    return NotFound(new { code = 400, message = "未找到符合条件的工艺流程信息" });
                }

                // 获取产品过程信息
                var productItems = await _context.birthProcessInfo
                    .Where(c => c.code == request.productSn)
                    .ToListAsync();

                if (!productItems.Any())
                {
                    //日志写入
                    await _logService.CompleteLogAsync(log, new { code = 400, message = $"未找到【{request.productSn}】在mes上的过程数据" });
                    return NotFound(new { code = 400, message = $"未找到【{request.productSn}】在mes上的过程数据" });
                }


                if (request.processedMode == "1")//返修
                {
                    //日志写入
                    await _logService.CompleteLogAsync(log, new
                    {
                        code = 200,
                        data = new { },
                        message = "进站成功",
                        timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                    });

                    return Ok(new
                    {
                        code = 200,
                        data = new { },
                        message = "进站成功",
                        timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                    });
                }

                switch (productItems[0].status)
                {
                    case 0:
                        JObject keyValuePairs = null;
                        JArray jArray = JArray.Parse(flowItems[0].flowdata ?? "[]");//找到对应的工序流程数据

                        if (processItems[0].wk_nm == productItems[0].station_name)
                        {

                            DateTime startdateTime = DateTime.Now;//开始时间

                            if (productItems[0].code_type == "cell")
                            {
                                var newModuleDataList1 = new List<Cell_data>
                                        {
                                           new Cell_data
                                           {
                                              station_name = productItems[0].station_name,
                                              station_code =productItems[0].station_number,
                                              process_status = 0,
                                              work_order_id = productItems[0].work_order,
                                              code =productItems[0].code,
                                              start_time = startdateTime,
                                              is_repair =0,
                                              //repair_time = request.process_route,
                                           },
                                         };
                                // 添加到数据库上下文
                                _context.cell_data.AddRange(newModuleDataList1);
                                // 保存到数据库
                                await _context.SaveChangesAsync();
                            }
                            else if (productItems[0].code_type == "model")
                            {

                                var newModuleDataList2 = new List<Module_data>
                                            {
                                                new Module_data
                                                {
                                                   station_name = productItems[0].station_name,
                                                   station_code =productItems[0].station_number,
                                                   process_status = 0,
                                                   work_order_id = productItems[0].work_order,
                                                   code =productItems[0].code,
                                                   start_time = startdateTime,
                                                   is_repair =0,
                                                  //repair_time = request.process_route,
                                                },
                                            };
                                // 添加到数据库上下文
                                _context.module_data.AddRange(newModuleDataList2);
                                // 保存到数据库
                                await _context.SaveChangesAsync();

                            }
                            else if (productItems[0].code_type == "pack")
                            {

                                var newModuleDataList3 = new List<Pack_data>
                                            {
                                              new Pack_data
                                              {
                                                 station_name = productItems[0].station_name,
                                                 station_code =productItems[0].station_number,
                                                 process_status = 0,
                                                 work_order_id = productItems[0].work_order,
                                                 code =productItems[0].code,
                                                 start_time = startdateTime,
                                                 is_repair =0,
                                                 //repair_time = request.process_route,
                                              },
                                            };
                                // 添加到数据库上下文
                                _context.pack_data.AddRange(newModuleDataList3);
                                // 保存到数据库
                                await _context.SaveChangesAsync();
                            }
                            else if (productItems[0].code_type == "subordinate")
                            {

                                var newModuleDataList4 = new List<Subordinate>
                                            {
                                              new Subordinate
                                              {
                                                 station_name = productItems[0].station_name,
                                                 station_code =productItems[0].station_number,
                                                 process_status = 0,
                                                 work_order_id = productItems[0].work_order,
                                                 code =productItems[0].code,
                                                 start_time = startdateTime,
                                                 is_repair =0,
                                                 //repair_time = request.process_route,
                                              },
                                            };
                                // 添加到数据库上下文
                                _context.subordinate.AddRange(newModuleDataList4);
                                // 保存到数据库
                                await _context.SaveChangesAsync();
                            }
                            else if (productItems[0].code_type == "subordinate2")
                            {

                                var newModuleDataList4 = new List<Subordinate2>
                                            {
                                              new Subordinate2
                                              {
                                                 station_name = productItems[0].station_name,
                                                 station_code =productItems[0].station_number,
                                                 process_status = 0,
                                                 work_order_id = productItems[0].work_order,
                                                 code =productItems[0].code,
                                                 start_time = startdateTime,
                                                 is_repair =0,
                                                 //repair_time = request.process_route,
                                              },
                                            };
                                // 添加到数据库上下文
                                _context.subordinate2.AddRange(newModuleDataList4);
                                // 保存到数据库
                                await _context.SaveChangesAsync();
                            }
                            else if (productItems[0].code_type == "subordinate3")
                            {

                                var newModuleDataList4 = new List<Subordinate3>
                                            {
                                              new Subordinate3
                                              {
                                                 station_name = productItems[0].station_name,
                                                 station_code =productItems[0].station_number,
                                                 process_status = 0,
                                                 work_order_id = productItems[0].work_order,
                                                 code =productItems[0].code,
                                                 start_time = startdateTime,
                                                 is_repair =0,
                                                 //repair_time = request.process_route,
                                              },
                                            };
                                // 添加到数据库上下文
                                _context.subordinate3.AddRange(newModuleDataList4);
                                // 保存到数据库
                                await _context.SaveChangesAsync();
                            }
                            // 更新数据
                            var updatedRows = await _context.birthProcessInfo
                                .Where(c => c.code == productItems[0].code)
                                .ExecuteUpdateAsync(setters => setters
                                     .SetProperty(item => item.status, 1)
                                     .SetProperty(item => item.is_repair, 2)
                                     .SetProperty(item => item.craft_code, flowItems[0].flow_code)
                                     .SetProperty(item => item.start_time, startdateTime)
                                    );

                            //日志写入
                            await _logService.CompleteLogAsync(log, new
                            {
                                code = 200,
                                data = new { },
                                message = "进站成功",
                                timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                            });
                            return Ok(new
                            {
                                code = 200,
                                data = new { },
                                message = "进站成功",
                                timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                            });
                        }
                        return BadRequest(new { code = 400, message = $"产品【{request.productSn}】在首工位未进站" });

                    case 1:
                        if (productItems[0].station_number == request.deviceCode)
                        {

                            DateTime startdateTime = DateTime.Now;//开始时间

                            if (productItems[0].code_type == "cell")
                            {
                                // 获取产品数据列表
                                var celldataTabl = await _context.cell_data
                                    .Where(c => c.station_code == processItems[0].wk_cd && c.code == request.productSn)
                                    .ToListAsync();

                                if (!celldataTabl.Any())
                                {
                                    var newModuleDataList1 = new List<Cell_data>
                                        {
                                           new Cell_data
                                           {
                                              station_name = productItems[0].station_name,
                                              station_code =productItems[0].station_number,
                                              process_status = 0,
                                              work_order_id = productItems[0].work_order,
                                              code =productItems[0].code,
                                              start_time = startdateTime,
                                              is_repair =0,
                                              //repair_time = request.process_route,
                                           },
                                         };
                                    // 添加到数据库上下文
                                    _context.cell_data.AddRange(newModuleDataList1);
                                    // 保存到数据库
                                    await _context.SaveChangesAsync();
                                }
                                else
                                {
                                    // 更新数据
                                    await _context.cell_data
                                        .Where(c => c.station_code == processItems[0].wk_cd && c.code == request.productSn)
                                        .ExecuteUpdateAsync(setters => setters
                                             .SetProperty(item => item.station_name, productItems[0].station_name)
                                             .SetProperty(item => item.station_code, productItems[0].station_number)
                                             .SetProperty(item => item.process_status, 0)
                                             .SetProperty(item => item.work_order_id, productItems[0].work_order)
                                             .SetProperty(item => item.code, productItems[0].code)
                                             .SetProperty(item => item.start_time, startdateTime)
                                             .SetProperty(item => item.is_repair, 0)
                                            );
                                }
                            }
                            else if (productItems[0].code_type == "model")
                            {
                                // 获取产品数据列表
                                var celldataTabl = await _context.module_data
                                    .Where(c => c.station_code == processItems[0].wk_cd && c.code == request.productSn)
                                    .ToListAsync();

                                if (!celldataTabl.Any())
                                {
                                    var newModuleDataList2 = new List<Module_data>
                                            {
                                                new Module_data
                                                {
                                                   station_name = productItems[0].station_name,
                                                   station_code =productItems[0].station_number,
                                                   process_status = 0,
                                                   work_order_id = productItems[0].work_order,
                                                   code =productItems[0].code,
                                                   start_time = startdateTime,
                                                   is_repair =0,
                                                  //repair_time = request.process_route,
                                                },
                                            };
                                    // 添加到数据库上下文
                                    _context.module_data.AddRange(newModuleDataList2);
                                    // 保存到数据库
                                    await _context.SaveChangesAsync();
                                }
                                else
                                {
                                    // 更新数据
                                    await _context.module_data
                                        .Where(c => c.station_code == processItems[0].wk_cd && c.code == request.productSn)
                                        .ExecuteUpdateAsync(setters => setters
                                             .SetProperty(item => item.station_name, productItems[0].station_name)
                                             .SetProperty(item => item.station_code, productItems[0].station_number)
                                             .SetProperty(item => item.process_status, 0)
                                             .SetProperty(item => item.work_order_id, productItems[0].work_order)
                                             .SetProperty(item => item.code, productItems[0].code)
                                             .SetProperty(item => item.start_time, startdateTime)
                                             .SetProperty(item => item.is_repair, 0)
                                            );
                                }
                            }
                            else if (productItems[0].code_type == "pack")
                            {
                                // 获取产品数据列表
                                var celldataTabl = await _context.pack_data
                                    .Where(c => c.station_code == processItems[0].wk_cd && c.code == request.productSn)
                                    .ToListAsync();

                                if (!celldataTabl.Any())
                                {
                                    var newModuleDataList3 = new List<Pack_data>
                                            {
                                              new Pack_data
                                              {
                                                 station_name = productItems[0].station_name,
                                                 station_code =productItems[0].station_number,
                                                 process_status = 0,
                                                 work_order_id = productItems[0].work_order,
                                                 code =productItems[0].code,
                                                 start_time = startdateTime,
                                                 is_repair =0,
                                                 //repair_time = request.process_route,
                                              },
                                            };
                                    // 添加到数据库上下文
                                    _context.pack_data.AddRange(newModuleDataList3);
                                    // 保存到数据库
                                    await _context.SaveChangesAsync();
                                }
                                else
                                {
                                    // 更新数据
                                    await _context.pack_data
                                        .Where(c => c.station_code == processItems[0].wk_cd && c.code == request.productSn)
                                        .ExecuteUpdateAsync(setters => setters
                                             .SetProperty(item => item.station_name, productItems[0].station_name)
                                             .SetProperty(item => item.station_code, productItems[0].station_number)
                                             .SetProperty(item => item.process_status, 0)
                                             .SetProperty(item => item.work_order_id, productItems[0].work_order)
                                             .SetProperty(item => item.code, productItems[0].code)
                                             .SetProperty(item => item.start_time, startdateTime)
                                             .SetProperty(item => item.is_repair, 0)
                                            );
                                }
                            }
                            else if (productItems[0].code_type == "subordinate")
                            {
                                // 获取产品数据列表
                                var celldataTabl = await _context.subordinate
                                    .Where(c => c.station_code == processItems[0].wk_cd && c.code == request.productSn)
                                    .ToListAsync();

                                if (!celldataTabl.Any())
                                {
                                    var newModuleDataList4 = new List<Subordinate>
                                            {
                                              new Subordinate
                                              {
                                                 station_name = productItems[0].station_name,
                                                 station_code =productItems[0].station_number,
                                                 process_status = 0,
                                                 work_order_id = productItems[0].work_order,
                                                 code =productItems[0].code,
                                                 start_time = startdateTime,
                                                 is_repair =0,
                                                 //repair_time = request.process_route,
                                              },
                                            };
                                    // 添加到数据库上下文
                                    _context.subordinate.AddRange(newModuleDataList4);
                                    // 保存到数据库
                                    await _context.SaveChangesAsync();
                                }
                                else
                                {
                                    // 更新数据
                                    await _context.subordinate
                                        .Where(c => c.station_code == processItems[0].wk_cd && c.code == request.productSn)
                                        .ExecuteUpdateAsync(setters => setters
                                             .SetProperty(item => item.station_name, productItems[0].station_name)
                                             .SetProperty(item => item.station_code, productItems[0].station_number)
                                             .SetProperty(item => item.process_status, 0)
                                             .SetProperty(item => item.work_order_id, productItems[0].work_order)
                                             .SetProperty(item => item.code, productItems[0].code)
                                             .SetProperty(item => item.start_time, startdateTime)
                                             .SetProperty(item => item.is_repair, 0)
                                            );
                                }
                            }
                            else if (productItems[0].code_type == "subordinate2")
                            {
                                // 获取产品数据列表
                                var celldataTabl = await _context.subordinate2
                                    .Where(c => c.station_code == processItems[0].wk_cd && c.code == request.productSn)
                                    .ToListAsync();

                                if (!celldataTabl.Any())
                                {
                                    var newModuleDataList4 = new List<Subordinate2>
                                            {
                                              new Subordinate2
                                              {
                                                 station_name = productItems[0].station_name,
                                                 station_code =productItems[0].station_number,
                                                 process_status = 0,
                                                 work_order_id = productItems[0].work_order,
                                                 code =productItems[0].code,
                                                 start_time = startdateTime,
                                                 is_repair =0,
                                                 //repair_time = request.process_route,
                                              },
                                            };
                                    // 添加到数据库上下文
                                    _context.subordinate2.AddRange(newModuleDataList4);
                                    // 保存到数据库
                                    await _context.SaveChangesAsync();
                                }
                                else
                                {
                                    // 更新数据
                                    await _context.subordinate2
                                        .Where(c => c.station_code == processItems[0].wk_cd && c.code == request.productSn)
                                        .ExecuteUpdateAsync(setters => setters
                                             .SetProperty(item => item.station_name, productItems[0].station_name)
                                             .SetProperty(item => item.station_code, productItems[0].station_number)
                                             .SetProperty(item => item.process_status, 0)
                                             .SetProperty(item => item.work_order_id, productItems[0].work_order)
                                             .SetProperty(item => item.code, productItems[0].code)
                                             .SetProperty(item => item.start_time, startdateTime)
                                             .SetProperty(item => item.is_repair, 0)
                                            );
                                }
                            }
                            else if (productItems[0].code_type == "subordinate3")
                            {
                                // 获取产品数据列表
                                var celldataTabl = await _context.subordinate3
                                    .Where(c => c.station_code == processItems[0].wk_cd && c.code == request.productSn)
                                    .ToListAsync();

                                if (!celldataTabl.Any())
                                {
                                    var newModuleDataList4 = new List<Subordinate3>
                                            {
                                              new Subordinate3
                                              {
                                                 station_name = productItems[0].station_name,
                                                 station_code =productItems[0].station_number,
                                                 process_status = 0,
                                                 work_order_id = productItems[0].work_order,
                                                 code =productItems[0].code,
                                                 start_time = startdateTime,
                                                 is_repair =0,
                                                 //repair_time = request.process_route,
                                              },
                                            };
                                    // 添加到数据库上下文
                                    _context.subordinate3.AddRange(newModuleDataList4);
                                    // 保存到数据库
                                    await _context.SaveChangesAsync();
                                }
                                else
                                {
                                    // 更新数据
                                    await _context.subordinate3
                                        .Where(c => c.station_code == processItems[0].wk_cd && c.code == request.productSn)
                                        .ExecuteUpdateAsync(setters => setters
                                             .SetProperty(item => item.station_name, productItems[0].station_name)
                                             .SetProperty(item => item.station_code, productItems[0].station_number)
                                             .SetProperty(item => item.process_status, 0)
                                             .SetProperty(item => item.work_order_id, productItems[0].work_order)
                                             .SetProperty(item => item.code, productItems[0].code)
                                             .SetProperty(item => item.start_time, startdateTime)
                                             .SetProperty(item => item.is_repair, 0)
                                            );
                                }
                            }
                            // 更新数据
                            var updatedRows = await _context.birthProcessInfo
                                .Where(c => c.code == productItems[0].code)
                                .ExecuteUpdateAsync(setters => setters
                                     .SetProperty(item => item.status, 1)
                                     .SetProperty(item => item.is_repair, 2)
                                     .SetProperty(item => item.craft_code, flowItems[0].flow_code)
                                     .SetProperty(item => item.start_time, startdateTime)
                                    );

                            //日志写入
                            await _logService.CompleteLogAsync(log, new
                            {
                                code = 200,
                                data = new { },
                                message = "进站成功",
                                timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                            });
                            return Ok(new
                            {
                                code = 200,
                                data = new { },
                                message = "进站成功",
                                timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                            });
                        }
                        else
                        {
                            //日志写入
                            await _logService.CompleteLogAsync(log, new { code = 400, message = $"产品【{request.productSn}】与上传工序不符，产品当前在【{productItems[0].station_name}】" });
                            return BadRequest(new { code = 400, message = $"产品【{request.productSn}】与上传工序不符，产品当前在【{productItems[0].station_name}】" });
                        }


                    case 2:
                        JObject keyValuePairs2 = null;
                        bool Tbool = false;
                        bool Abool = false;
                        JArray jArray2 = JArray.Parse(flowItems[0].flowdata ?? "[]");//找到对应的工序流程数据
                        foreach (var item in jArray2)
                        {
                            if (item["Process"].ToString() == productItems[0].station_name)
                            {
                                keyValuePairs2 = JObject.Parse(item.ToString());
                                Tbool = true;
                                break;
                            }
                        }
                        if (!Tbool)
                        {
                            //日志写入
                            await _logService.CompleteLogAsync(log, new { code = 400, message = $"在mes工艺流程中未找到设备编号【{productItems[0].station_name}】" });
                            return NotFound(new { code = 400, message = $"在mes工艺流程中未找到设备编号【{productItems[0].station_name}】" });
                        }


                        JObject keyValuePairs3 = null;
                        foreach (var item in jArray2)
                        {
                            if (int.Parse(item["Order"].ToString()) > int.Parse(keyValuePairs2["Order"].ToString()) && (item["Status"].ToString() == "1"))//判断下一个工序，是否已启用，没启用的话直接跳过
                            {
                                keyValuePairs3 = JObject.Parse(item.ToString());
                                Abool = true;

                                if (keyValuePairs3["Process"].ToString() != processItems[0].wk_nm)
                                {
                                    //日志写入
                                    await _logService.CompleteLogAsync(log, new { code = 400, message = $"产品【{request.productSn}】当前工序在【{keyValuePairs3["Process"]}】，与设备上传工序不符。" });
                                    return BadRequest(new { code = 400, message = $"产品【{request.productSn}】当前工序在【{keyValuePairs3["Process"]}】，与设备上传工序不符。" });
                                }

                                break;
                            }

                        }
                        if (!Abool)
                        {
                            //日志写入
                            await _logService.CompleteLogAsync(log, new { code = 400, message = $"产品【{request.productSn}】已完成，无法再次进站" });
                            return BadRequest(new { code = 400, message = $"产品【{request.productSn}】已完成，无法再次进站" });
                        }


                        var processItemscx = await _context.process_info.Where(c => c.wk_nm == keyValuePairs3["Process"].ToString()).ToListAsync();

                        // 直接通过code列定位并更新数据，不先查询到内存
                        var updatedRows2 = await _context.birthProcessInfo
                            .Where(c => c.code == productItems[0].code)
                            .ExecuteUpdateAsync(setters => setters
                                 .SetProperty(item => item.status, 1)
                                 .SetProperty(item => item.is_repair, 2)
                                 .SetProperty(item => item.craft_code, flowItems[0].flow_code)
                                 .SetProperty(item => item.station_number, processItemscx[0].wk_cd)
                                 .SetProperty(item => item.station_name, processItemscx[0].wk_nm)
                                );


                        if (productItems[0].code_type == "cell")
                        {

                            var newcellDataList = new List<Cell_data>
                                            {
                                              new Cell_data
                                              {
                                                 station_name = processItemscx[0].wk_nm,
                                                 station_code =processItemscx[0].wk_cd,
                                                 work_order_id = productItems[0].work_order,
                                                 code =productItems[0].code,
                                                 start_time = DateTime.Now,
                                                 is_repair =0,
                                                 //repair_time = request.process_route,
                                              },
                                            };
                            // 添加到数据库上下文
                            _context.cell_data.AddRange(newcellDataList);
                        }
                        else if (productItems[0].code_type == "model")
                        {

                            var newModuleDataList = new List<Module_data>
                                            {
                                              new Module_data
                                              {
                                                 station_name = processItemscx[0].wk_nm,
                                                 station_code =processItemscx[0].wk_cd,
                                                 work_order_id = productItems[0].work_order,
                                                 code =productItems[0].code,
                                                 start_time = DateTime.Now,
                                                 is_repair =0,
                                                 //repair_time = request.process_route,
                                              },
                                            };
                            // 添加到数据库上下文
                            _context.module_data.AddRange(newModuleDataList);
                        }
                        else if (productItems[0].code_type == "pack")
                        {

                            var newPackDataList = new List<Pack_data>
                                            {
                                              new Pack_data
                                              {
                                                 station_name = processItemscx[0].wk_nm,
                                                 station_code =processItemscx[0].wk_cd,
                                                 work_order_id = productItems[0].work_order,
                                                 code =productItems[0].code,
                                                 start_time = DateTime.Now,
                                                 is_repair =0,
                                                 //repair_time = request.process_route,
                                              },
                                            };
                            // 添加到数据库上下文
                            _context.pack_data.AddRange(newPackDataList);
                        }
                        else if (productItems[0].code_type == "subordinate")
                        {

                            var newsubordinateDataList = new List<Subordinate>
                                            {
                                              new Subordinate
                                              {
                                                 station_name = processItemscx[0].wk_nm,
                                                 station_code =processItemscx[0].wk_cd,
                                                 work_order_id = productItems[0].work_order,
                                                 code =productItems[0].code,
                                                 start_time = DateTime.Now,
                                                 is_repair =0,
                                                 //repair_time = request.process_route,
                                              },
                                            };
                            // 添加到数据库上下文
                            _context.subordinate.AddRange(newsubordinateDataList);
                        }
                        else if (productItems[0].code_type == "subordinate2")
                        {

                            var newsubordinateDataList = new List<Subordinate2>
                                            {
                                              new Subordinate2
                                              {
                                                 station_name = processItemscx[0].wk_nm,
                                                 station_code =processItemscx[0].wk_cd,
                                                 work_order_id = productItems[0].work_order,
                                                 code =productItems[0].code,
                                                 start_time = DateTime.Now,
                                                 is_repair =0,
                                                 //repair_time = request.process_route,
                                              },
                                            };
                            // 添加到数据库上下文
                            _context.subordinate2.AddRange(newsubordinateDataList);
                        }
                        else if (productItems[0].code_type == "subordinate3")
                        {

                            var newsubordinateDataList = new List<Subordinate3>
                                            {
                                              new Subordinate3
                                              {
                                                 station_name = processItemscx[0].wk_nm,
                                                 station_code =processItemscx[0].wk_cd,
                                                 work_order_id = productItems[0].work_order,
                                                 code =productItems[0].code,
                                                 start_time = DateTime.Now,
                                                 is_repair =0,
                                                 //repair_time = request.process_route,
                                              },
                                            };
                            // 添加到数据库上下文
                            _context.subordinate3.AddRange(newsubordinateDataList);
                        }
                        // 保存更改
                        int index = await _context.SaveChangesAsync(); // 返回受影响的行数

                        //日志写入
                        await _logService.CompleteLogAsync(log, new
                        {
                            code = 200,
                            data = new { },
                            message = "进站成功",
                            timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                        });
                        return Ok(new
                        {
                            code = 200,
                            data = new { },
                            message = "进站成功",
                            timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                        });
                    case 3:
                        //日志写入
                        await _logService.CompleteLogAsync(log, new { code = 400, message = $"产品【{request.productSn}】，NG锁定" });
                        return BadRequest(new { code = 400, message = $"产品【{request.productSn}】，NG锁定" });
                    case 4:
                        //日志写入
                        await _logService.CompleteLogAsync(log, new { code = 400, message = $"产品【{request.productSn}】已完成，无法再次进站" });
                        return BadRequest(new { code = 400, message = $"产品【{request.productSn}】已完成，无法再次进站" });
                    default:
                        //日志写入
                        await _logService.CompleteLogAsync(log, new { code = 500, message = $"产品【{request.productSn}】，状态异常" });
                        return BadRequest(new { code = 500, message = $"产品【{request.productSn}】，状态异常" });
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
                //日志写入
                await _logService.CompleteLogAsync(log, new
                {
                    code = 500,
                    message = "处理失败：" + errorMessage,
                });
                return StatusCode(500, new
                {
                    code = 500,
                    message = "处理失败：" + errorMessage,
                    error = errorMessage  // 这里会显示具体原因，如字段超长、约束冲突等
                });
            }
        }

        /// <summary>
        /// 出站
        /// </summary>
        /// <param name="request">查询参数（包含code和type）</param>
        /// <returns>返回步骤列表、处理数据、当前步骤索引和总步骤数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="400">参数错误（code或type为空）</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> outbound([FromBody] outboundRequest request)
        {
            // 初始化日志
            var log = _logService.InitLog("outbound", request, HttpContext);

            try
            {

                // 获取产品过程信息
                var productItems = await _context.birthProcessInfo
                    .Where(c => c.code == request.productSn)
                    .ToListAsync();
                if (request.processedMode != "1")
                {

                    if (!productItems.Any())
                    {
                        //日志写入
                        await _logService.CompleteLogAsync(log, new { code = 400, message = $"未找到【{request.deviceCode}】在mes上的过程数据" });
                        return NotFound(new { code = 400, message = $"未找到【{request.deviceCode}】在mes上的过程数据" });
                    }

                    if (productItems[0].status == 3)
                    {
                        //日志写入
                        await _logService.CompleteLogAsync(log, new { code = 400, message = $"产品【{request.productSn}】在【{productItems[0].station_name}】NG锁定，请在MES端操作解锁" });
                        return BadRequest(new { code = 400, message = $"产品【{request.productSn}】在【{productItems[0].station_name}】NG锁定，请在MES端操作解锁" });
                    }

                    if (productItems[0].status != 1)
                    {
                        //日志写入
                        await _logService.CompleteLogAsync(log, new { code = 400, message = $"未查询到产品【{request.productSn}】的进站信息" });
                        return BadRequest(new { code = 400, message = $"未查询到产品【{request.productSn}】的进站信息" });
                    }

                    if (productItems[0].station_number != request.deviceCode)
                    {
                        //日志写入
                        await _logService.CompleteLogAsync(log, new { code = 400, message = $"产品【{request.productSn}】的不在当前工序，产品当前在【{productItems[0].station_name}】" });
                        return BadRequest(new { code = 400, message = $"产品【{request.productSn}】的不在当前工序，产品当前在【{productItems[0].station_name}】" });
                    }

                }


                // 获取工单列表
                var workItems = await _context.work_order_info
                    .Where(c => c.work_type == productItems[0].code_type && c.status == 2)
                    .ToListAsync();

                if (!workItems.Any())
                {
                    //日志写入
                    await _logService.CompleteLogAsync(log, new { code = 400, message = "未找到符合条件的工单信息" });
                    return NotFound(new { code = 400, message = "未找到符合条件的工单信息" });
                }

                // 获取配方列表
                var recipeItems = await _context.recipe
                    .Where(c => c.formula_number == workItems[0].recipe)
                    .ToListAsync();
                if (!recipeItems.Any())
                { //日志写入
                    await _logService.CompleteLogAsync(log, new { code = 400, message = "未找到符合条件的配方信息" });
                    return NotFound(new { code = 400, message = "未找到符合条件的配方信息" });
                }

                // 获取工艺流程
                var flowItems = await _context.process_flow
                    .Where(c => c.flow_code == workItems[0].process_route)
                    .ToListAsync();

                if (!flowItems.Any())
                {
                    //日志写入
                    await _logService.CompleteLogAsync(log, new { code = 400, message = "未找到符合条件的工艺流程信息" });
                    return NotFound(new { code = 400, message = "未找到符合条件的工艺流程信息" });
                }

                bool Tbool = false;
                bool Abool = false;// 判断是否是最后一个工序
                JArray jArray1 = JArray.Parse(recipeItems[0].formula_data);//这里面是一个配方里面的参数
                JArray jArraymaterial = JArray.Parse(recipeItems[0].material_data);//这里面是一个配方里面的物料
                JArray TestArray = new JArray();
                if (request.processedMode != "1")//返修
                {
                    JObject keyValuePairs2 = null;
                    JArray jArray2 = JArray.Parse(flowItems[0].flowdata ?? "[]");//找到对应的工序流程数据
                    foreach (var item in jArray2)
                    {
                        if (item["Process"].ToString() == productItems[0].station_name)
                        {
                            keyValuePairs2 = JObject.Parse(item.ToString());
                            Tbool = true;
                            break;
                        }
                    }
                    if (!Tbool)
                    {
                        //日志写入
                        await _logService.CompleteLogAsync(log, new { code = 400, message = $"在mes工艺流程中未找到设备编号【{productItems[0].station_name}】" });
                        return NotFound(new { code = 400, message = $"在mes工艺流程中未找到设备编号【{productItems[0].station_name}】" });
                    }

                    JObject keyValuePairs3 = null;
                    foreach (var item in jArray2)
                    {
                        if (int.Parse(item["Order"].ToString()) > int.Parse(keyValuePairs2["Order"].ToString()) && (item["Status"].ToString() == "1"))//判断下一个工序，是否已启用，没启用的话直接跳过
                        {
                            keyValuePairs3 = JObject.Parse(item.ToString());
                            Abool = true;
                            break;
                        }

                    }

                    // 筛选出selecting_processes为"OCV测试"的元素，并创建新的JArray
                    TestArray = new JArray(
                       jArray1.Where(item =>
                           item["selecting_processes"] != null &&
                           item["selecting_processes"].ToString() == productItems[0].station_name
                       )
                   );
                }
                else
                {
                    // 获取工序列表
                    var processItems = await _context.process_info
                        .Where(c => c.wk_cd == request.deviceCode)
                        .ToListAsync();

                    if (!processItems.Any())
                    {
                        //日志写入
                        await _logService.CompleteLogAsync(log, new { code = 400, message = $"未找到【{request.deviceCode}】在mes上的配置" });
                        return NotFound(new { code = 400, message = $"未找到【{request.deviceCode}】在mes上的配置" });
                    }


                    // 筛选出selecting_processes为"OCV测试"的元素，并创建新的JArray
                    TestArray = new JArray(
                       jArray1.Where(item =>
                           item["selecting_processes"] != null &&
                           item["selecting_processes"].ToString() == processItems[0].wk_nm
                       )
                   );
                }

                JArray materialArray = new JArray(jArraymaterial.Where(item => item["selecting_processes"] != null && item["selecting_processes"].ToString() == productItems[0].station_name));

                DateTime dateTime = DateTime.Now;
                List<Individual_materials> materialslist = new List<Individual_materials>();//存储物料信息
                StringBuilder csInfo = new StringBuilder(10240);//数据可能比较长，所以先定义字符串长度
                List<JObject> paramData = new List<JObject>();//专门存储处理完的上传参数项;
                List<Stopover_data_table> result = new List<Stopover_data_table>();//存储过站数据
                bool Judgment = false;//判断参数是否上传
                bool Judgmentmaterial = false;//判断物料是否上传
                bool ParamUltra = false;//参数超限标记

                //有物料上传的时候才获取物料列表
                if (jArraymaterial.Count > 0)
                {
                    // 获取物料列表
                    var materialItems = await _context.bom_info.ToListAsync();
                    if (!materialItems.Any())
                    {
                        //日志写入
                        await _logService.CompleteLogAsync(log, new { code = 400, message = "BOM未配置物料信息" });
                        return NotFound(new { code = 400, message = "BOM未配置物料信息" });
                    }

                    //物料检索
                    foreach (var itemp in materialArray)
                    {
                        //获取物料列表
                        Bom_info? bomInfo = materialItems.FirstOrDefault(item => item.materialName == itemp["material"].ToString());
                        if (bomInfo == null)
                        {
                            //日志写入
                            await _logService.CompleteLogAsync(log, new { code = 400, message = $"物料：【{itemp["material"]}】未在mes上配置BOM表中存在" });
                            return BadRequest(new { code = 400, message = $"物料：【{itemp["material"]}】未在mes上配置BOM表中存在" });
                        }


                        var firstMatch = request.materials.FirstOrDefault(item => item.scanNumber == itemp["order"].ToString());
                        if (firstMatch == null)
                        {
                            if (itemp["verification"].ToString() == "0")//1是开启校验，0是不开启校验,不开校验默认不上传
                                continue;
                            csInfo.Append($"物料：【{itemp["material"]}】未上传，");
                            Judgmentmaterial = true;
                            continue;
                        }

                        //校验规则
                        if (bomInfo.materialName != firstMatch.materialName || bomInfo.materialCode != firstMatch.materialCode)
                        {
                            //日志写入
                            await _logService.CompleteLogAsync(log, new { code = 400, message = $"物料：【{itemp["material"]}】，物料编码或名称与需要上传的物料不符" });

                            return BadRequest(new { code = 400, message = $"物料：【{itemp["material"]}】，物料编码或名称与需要上传的物料不符" });
                        }

                        //校验规则
                        if (!function.IsMatch(bomInfo.rule, firstMatch.materialSn))
                        {
                            //日志写入
                            await _logService.CompleteLogAsync(log, new { code = 400, message = $"物料：【{itemp["material"]}】，条码：【{firstMatch.materialSn}】规则校验失败" });

                            return BadRequest(new { code = 400, message = $"物料：【{itemp["material"]}】，条码：【{firstMatch.materialSn}】规则校验失败" });
                        }

                        Individual_materials individual_Materials = new Individual_materials();
                        individual_Materials.materialSn = firstMatch.materialSn;
                        individual_Materials.SNcode = request.productSn;
                        individual_Materials.materialName = bomInfo.materialName;
                        individual_Materials.materialCode = bomInfo.materialCode;
                        individual_Materials.create_time = DateTime.Now;
                        individual_Materials.deviceCode = request.deviceCode;
                        individual_Materials.type = productItems[0].code_type;


                        if (materialslist.Any(item => item.materialSn == individual_Materials.materialSn))
                        {
                            //日志写入
                            await _logService.CompleteLogAsync(log, new { code = 400, message = $"物料：【{itemp["material"]}】，上传参数中出现重复" });

                            return BadRequest(new { code = 400, message = $"物料：【{itemp["material"]}】，上传参数中出现重复" });
                        }

                        materialslist.Add(individual_Materials);

                    }
                    if (Judgmentmaterial)//物料未上传，不锁包
                    {
                        //日志写入
                        await _logService.CompleteLogAsync(log, new { code = 400, message = csInfo.ToString() });
                        return BadRequest(new { code = 400, message = csInfo.ToString() });
                    }

                }

                //参数检索
                foreach (var itemp in TestArray)
                {
                    //（如果有多个相同参数只返回第一个）
                    var firstMatch = request.Params.FirstOrDefault(item => item.paramCode == itemp["parameter_code"].ToString());
                    if (firstMatch == null)
                    {
                        if (itemp["verification"].ToString() == "0")//1是开启校验，0是不开启校验,不开校验默认不上传
                            continue;
                        csInfo.Append($"参数项：【{itemp["parameter_name"]}】未上传，");
                        Judgment = true;
                        continue;
                    }

                    if (Judgment)//如果有一个参数未上传，就不处理后面的数据了，把所有数据都循环完，然后看看还有没有没上传的
                        continue;

                    JObject valuePairs = JObject.Parse(itemp.ToString());
                    valuePairs["parameter_value"] = firstMatch.paramValue.ToString();
                    valuePairs["paramResult"] = "1";//1OK
                    valuePairs["code"] = request.productSn;
                    valuePairs["Devicecode"] = request.deviceCode;
                    valuePairs["Work"] = workItems[0].order_code;
                    valuePairs["is_repair"] = request.processedMode == "1" ? 1 : 0;//0是非返修，1返修
                    valuePairs["create_time"] = dateTime;
                    valuePairs.Remove("id"); // 直接删除id字段
                    paramData.Add(valuePairs);

                    if (itemp["verification"].ToString() == "1")//1是开启校验，0是不开启校验
                    {
                        // 上限判断
                        if (Convert.ToSingle(firstMatch.paramValue) > Convert.ToSingle(itemp["parameter_upper"]))
                        {
                            csInfo.Append($"【参数项：【{itemp["parameter_name"]}】超上限，上限范围：{itemp["parameter_upper"]}】");
                            ParamUltra = true;
                            valuePairs["paramResult"] = "0";//NG
                            var paramitem2 = valuePairs.ToObject<Stopover_data_table>();
                            result.Add(paramitem2);
                            continue;
                        }

                        // 下限判断
                        if (Convert.ToSingle(firstMatch.paramValue) < Convert.ToSingle(itemp["parameter_lower"]))
                        {
                            csInfo.Append($"【参数项：【{itemp["parameter_name"]}】超下限，下限范围：{itemp["parameter_lower"]}】");
                            ParamUltra = true;
                            valuePairs["paramResult"] = "0";//NG
                            var paramitem3 = valuePairs.ToObject<Stopover_data_table>();
                            result.Add(paramitem3);
                            continue;
                        }
                    }

                    var paramitem = valuePairs.ToObject<Stopover_data_table>();
                    result.Add(paramitem);
                }

                if (Judgment)//参数项未上传，不锁包
                {
                    //日志写入
                    await _logService.CompleteLogAsync(log, new { code = 400, message = csInfo.ToString() });
                    return BadRequest(new { code = 400, message = csInfo.ToString() });
                }


                if (ParamUltra)//参数超限，锁包
                {
                    DateTime NGenddateTime = DateTime.Now;//结束时间
                    if (request.processedMode != "1")
                    {

                        // 直接通过code列定位并更新数据，不先查询到内存
                        await _context.birthProcessInfo
                             .Where(c => c.code == productItems[0].code)
                             .ExecuteUpdateAsync(setters => setters
                                 .SetProperty(item => item.status, 3));//OK标识写入

                        switch (productItems[0].code_type)//判断类型
                        {
                            case "cell":
                                // 直接通过code列定位并更新数据，不先查询到内存
                                await _context.cell_data
                                     .Where(c => c.code == productItems[0].code && c.station_code == productItems[0].station_number)
                                     .ExecuteUpdateAsync(setters => setters
                                         .SetProperty(item => item.process_data, JsonConvert.SerializeObject(paramData, Newtonsoft.Json.Formatting.Indented))
                                          .SetProperty(item => item.process_status, 2)
                                           .SetProperty(item => item.end_time, NGenddateTime));//OK标识写入
                                break;
                            case "model":
                                // 直接通过code列定位并更新数据，不先查询到内存
                                await _context.module_data
                                     .Where(c => c.code == productItems[0].code && c.station_code == productItems[0].station_number)
                                     .ExecuteUpdateAsync(setters => setters
                                         .SetProperty(item => item.process_data, JsonConvert.SerializeObject(paramData, Newtonsoft.Json.Formatting.Indented))
                                          .SetProperty(item => item.process_status, 2)
                                           .SetProperty(item => item.end_time, NGenddateTime));//OK标识写入
                                break;
                            case "pack":
                                // 直接通过code列定位并更新数据，不先查询到内存
                                await _context.pack_data
                                     .Where(c => c.code == productItems[0].code && c.station_code == productItems[0].station_number)
                                     .ExecuteUpdateAsync(setters => setters
                                         .SetProperty(item => item.process_data, JsonConvert.SerializeObject(paramData, Newtonsoft.Json.Formatting.Indented))
                                          .SetProperty(item => item.process_status, 2)
                                           .SetProperty(item => item.end_time, NGenddateTime));//OK标识写入
                                break;
                            case "subordinate":
                                // 直接通过code列定位并更新数据，不先查询到内存
                                await _context.subordinate
                                     .Where(c => c.code == productItems[0].code && c.station_code == productItems[0].station_number)
                                     .ExecuteUpdateAsync(setters => setters
                                         .SetProperty(item => item.process_data, JsonConvert.SerializeObject(paramData, Newtonsoft.Json.Formatting.Indented))
                                          .SetProperty(item => item.process_status, 2)
                                           .SetProperty(item => item.end_time, NGenddateTime));//OK标识写入
                                break;
                            case "subordinate2":
                                // 直接通过code列定位并更新数据，不先查询到内存
                                await _context.subordinate2
                                     .Where(c => c.code == productItems[0].code && c.station_code == productItems[0].station_number)
                                     .ExecuteUpdateAsync(setters => setters
                                         .SetProperty(item => item.process_data, JsonConvert.SerializeObject(paramData, Newtonsoft.Json.Formatting.Indented))
                                          .SetProperty(item => item.process_status, 2)
                                           .SetProperty(item => item.end_time, NGenddateTime));//OK标识写入
                                break;
                            case "subordinate3":
                                // 直接通过code列定位并更新数据，不先查询到内存
                                await _context.subordinate3
                                     .Where(c => c.code == productItems[0].code && c.station_code == productItems[0].station_number)
                                     .ExecuteUpdateAsync(setters => setters
                                         .SetProperty(item => item.process_data, JsonConvert.SerializeObject(paramData, Newtonsoft.Json.Formatting.Indented))
                                          .SetProperty(item => item.process_status, 2)
                                           .SetProperty(item => item.end_time, NGenddateTime));//OK标识写入
                                break;
                            default:
                                break;
                        }


                        //存储过站数据
                        var newDataList = result;
                        // 添加到数据库上下文
                        _context.stopover_data_table.AddRange(newDataList);
                        // 保存到数据库
                        await _context.SaveChangesAsync();
                        //日志写入
                        await _logService.CompleteLogAsync(log, new { code = 400, message = csInfo.ToString() + "产品已锁定，请到MES端操作解锁" });
                        return BadRequest(new { code = 400, message = csInfo.ToString() + "产品已锁定，请到MES端操作解锁" });
                    }
                    else
                    {
                        switch (productItems[0].code_type)//判断类型
                        {
                            case "cell":
                                // 直接通过code列定位并更新数据，不先查询到内存
                                await _context.cell_data
                                     .Where(c => c.code == productItems[0].code && c.station_code == productItems[0].station_number)
                                     .ExecuteUpdateAsync(setters => setters
                                         .SetProperty(item => item.process_data, JsonConvert.SerializeObject(paramData, Newtonsoft.Json.Formatting.Indented))
                                          .SetProperty(item => item.process_status, 2)
                                           .SetProperty(item => item.end_time, NGenddateTime));//OK标识写入

                                break;
                            case "model":
                                // 直接通过code列定位并更新数据，不先查询到内存
                                await _context.module_data
                                     .Where(c => c.code == productItems[0].code && c.station_code == productItems[0].station_number)
                                     .ExecuteUpdateAsync(setters => setters
                                         .SetProperty(item => item.process_data, JsonConvert.SerializeObject(paramData, Newtonsoft.Json.Formatting.Indented))
                                          .SetProperty(item => item.process_status, 2)
                                           .SetProperty(item => item.end_time, NGenddateTime));//OK标识写入
                                break;
                            case "pack":
                                // 直接通过code列定位并更新数据，不先查询到内存
                                await _context.pack_data
                                     .Where(c => c.code == productItems[0].code && c.station_code == productItems[0].station_number)
                                     .ExecuteUpdateAsync(setters => setters
                                         .SetProperty(item => item.process_data, JsonConvert.SerializeObject(paramData, Newtonsoft.Json.Formatting.Indented))
                                          .SetProperty(item => item.process_status, 2)
                                           .SetProperty(item => item.end_time, NGenddateTime));//OK标识写入
                                break;
                            case "subordinate":
                                // 直接通过code列定位并更新数据，不先查询到内存
                                await _context.subordinate
                                     .Where(c => c.code == productItems[0].code && c.station_code == productItems[0].station_number)
                                     .ExecuteUpdateAsync(setters => setters
                                         .SetProperty(item => item.process_data, JsonConvert.SerializeObject(paramData, Newtonsoft.Json.Formatting.Indented))
                                          .SetProperty(item => item.process_status, 2)
                                           .SetProperty(item => item.end_time, NGenddateTime));//OK标识写入
                                break;
                            case "subordinate2":
                                // 直接通过code列定位并更新数据，不先查询到内存
                                await _context.subordinate2
                                     .Where(c => c.code == productItems[0].code && c.station_code == productItems[0].station_number)
                                     .ExecuteUpdateAsync(setters => setters
                                         .SetProperty(item => item.process_data, JsonConvert.SerializeObject(paramData, Newtonsoft.Json.Formatting.Indented))
                                          .SetProperty(item => item.process_status, 2)
                                           .SetProperty(item => item.end_time, NGenddateTime));//OK标识写入
                                break;
                            case "subordinate3":
                                // 直接通过code列定位并更新数据，不先查询到内存
                                await _context.subordinate3
                                     .Where(c => c.code == productItems[0].code && c.station_code == productItems[0].station_number)
                                     .ExecuteUpdateAsync(setters => setters
                                         .SetProperty(item => item.process_data, JsonConvert.SerializeObject(paramData, Newtonsoft.Json.Formatting.Indented))
                                          .SetProperty(item => item.process_status, 2)
                                           .SetProperty(item => item.end_time, NGenddateTime));//OK标识写入
                                break;
                            default:
                                break;
                        }

                        //存储过站数据
                        var newDataList = result;
                        // 添加到数据库上下文
                        _context.stopover_data_table.AddRange(newDataList);
                        // 保存到数据库
                        await _context.SaveChangesAsync();
                        //日志写入
                        await _logService.CompleteLogAsync(log, new { code = 400, message = csInfo.ToString() + "产品NG，返修可重复上传数据，无需在MES端操作" });
                        return BadRequest(new { code = 400, message = csInfo.ToString() + "产品NG，返修可重复上传数据，无需在MES端操作" });
                    }
                }

                DateTime enddateTime = DateTime.Now;//结束时间
                switch (productItems[0].code_type)//判断类型
                {
                    case "cell":
                        if (request.processedMode != "1")
                        {
                            // 直接通过code列定位并更新数据，不先查询到内存
                            if (!Abool)
                            {
                                await _context.birthProcessInfo
                               .Where(c => c.code == productItems[0].code)
                               .ExecuteUpdateAsync(setters => setters
                                   .SetProperty(item => item.status, 4)
                                   .SetProperty(item => item.end_time, enddateTime));//已完成标识写入
                            }
                            else
                            {
                                await _context.birthProcessInfo
                                .Where(c => c.code == productItems[0].code)
                                .ExecuteUpdateAsync(setters => setters
                                    .SetProperty(item => item.status, 2));//OK标识写入
                            }
                        }
                        // 直接通过code列定位并更新数据，不先查询到内存
                        await _context.cell_data
                             .Where(c => c.code == productItems[0].code && c.station_code == productItems[0].station_number)
                             .ExecuteUpdateAsync(setters => setters
                                 .SetProperty(item => item.process_data, JsonConvert.SerializeObject(paramData, Newtonsoft.Json.Formatting.Indented))
                                  .SetProperty(item => item.process_status, 1)
                                   .SetProperty(item => item.end_time, enddateTime));//OK标识写入

                        if (materialslist.Count > 0)
                        {
                            // 批量添加到数据库上下文
                            _context.individual_materials.AddRange(materialslist);
                            // 一次性提交所有新增
                            //await _context.SaveChangesAsync();
                        }

                        break;
                    case "model":
                        if (request.processedMode != "1")
                        {
                            // 直接通过code列定位并更新数据，不先查询到内存
                            if (!Abool)
                            {
                                await _context.birthProcessInfo
                               .Where(c => c.code == productItems[0].code)
                               .ExecuteUpdateAsync(setters => setters
                                   .SetProperty(item => item.status, 4)
                                   .SetProperty(item => item.end_time, enddateTime));//已完成标识写入
                            }
                            else
                            {
                                await _context.birthProcessInfo
                                .Where(c => c.code == productItems[0].code)
                                .ExecuteUpdateAsync(setters => setters
                                    .SetProperty(item => item.status, 2));//OK标识写入
                            }
                        }
                        // 直接通过code列定位并更新数据，不先查询到内存
                        await _context.module_data
                             .Where(c => c.code == productItems[0].code && c.station_code == productItems[0].station_number)
                             .ExecuteUpdateAsync(setters => setters
                                 .SetProperty(item => item.process_data, JsonConvert.SerializeObject(paramData, Newtonsoft.Json.Formatting.Indented))
                                  .SetProperty(item => item.process_status, 1)
                                   .SetProperty(item => item.end_time, enddateTime));//OK标识写入


                        if (materialslist.Count > 0)
                        {
                            // 批量添加到数据库上下文
                            _context.individual_materials.AddRange(materialslist);
                            // 一次性提交所有新增
                            //await _context.SaveChangesAsync();
                        }
                        break;
                    case "pack":
                        if (request.processedMode != "1")
                        {
                            // 直接通过code列定位并更新数据，不先查询到内存
                            if (!Abool)
                            {
                                await _context.birthProcessInfo
                               .Where(c => c.code == productItems[0].code)
                               .ExecuteUpdateAsync(setters => setters
                                   .SetProperty(item => item.status, 4)
                                   .SetProperty(item => item.end_time, enddateTime));//已完成标识写入
                            }
                            else
                            {
                                await _context.birthProcessInfo
                                .Where(c => c.code == productItems[0].code)
                                .ExecuteUpdateAsync(setters => setters
                                    .SetProperty(item => item.status, 2));//OK标识写入
                            }
                        }

                        // 直接通过code列定位并更新数据，不先查询到内存
                        await _context.pack_data
                             .Where(c => c.code == productItems[0].code && c.station_code == productItems[0].station_number)
                             .ExecuteUpdateAsync(setters => setters
                                 .SetProperty(item => item.process_data, JsonConvert.SerializeObject(paramData, Newtonsoft.Json.Formatting.Indented))
                                  .SetProperty(item => item.process_status, 1)
                                   .SetProperty(item => item.end_time, enddateTime));//OK标识写入


                        if (materialslist.Count > 0)
                        {
                            // 批量添加到数据库上下文
                            _context.individual_materials.AddRange(materialslist);
                            // 一次性提交所有新增
                            //await _context.SaveChangesAsync();
                        }
                        break;
                    case "subordinate":
                        if (request.processedMode != "1")
                        {
                            // 直接通过code列定位并更新数据，不先查询到内存
                            if (!Abool)
                            {
                                await _context.birthProcessInfo
                               .Where(c => c.code == productItems[0].code)
                               .ExecuteUpdateAsync(setters => setters
                                   .SetProperty(item => item.status, 4)
                                   .SetProperty(item => item.end_time, enddateTime));//已完成标识写入
                            }
                            else
                            {
                                await _context.birthProcessInfo
                                .Where(c => c.code == productItems[0].code)
                                .ExecuteUpdateAsync(setters => setters
                                    .SetProperty(item => item.status, 2));//OK标识写入
                            }
                        }

                        // 直接通过code列定位并更新数据，不先查询到内存
                        await _context.subordinate
                             .Where(c => c.code == productItems[0].code && c.station_code == productItems[0].station_number)
                             .ExecuteUpdateAsync(setters => setters
                                 .SetProperty(item => item.process_data, JsonConvert.SerializeObject(paramData, Newtonsoft.Json.Formatting.Indented))
                                  .SetProperty(item => item.process_status, 1)
                                   .SetProperty(item => item.end_time, enddateTime));//OK标识写入


                        if (materialslist.Count > 0)
                        {
                            // 批量添加到数据库上下文
                            _context.individual_materials.AddRange(materialslist);
                            // 一次性提交所有新增
                            //await _context.SaveChangesAsync();
                        }
                        break;
                    case "subordinate2":
                        if (request.processedMode != "1")
                        {
                            // 直接通过code列定位并更新数据，不先查询到内存
                            if (!Abool)
                            {
                                await _context.birthProcessInfo
                               .Where(c => c.code == productItems[0].code)
                               .ExecuteUpdateAsync(setters => setters
                                   .SetProperty(item => item.status, 4)
                                   .SetProperty(item => item.end_time, enddateTime));//已完成标识写入
                            }
                            else
                            {
                                await _context.birthProcessInfo
                                .Where(c => c.code == productItems[0].code)
                                .ExecuteUpdateAsync(setters => setters
                                    .SetProperty(item => item.status, 2));//OK标识写入
                            }
                        }

                        // 直接通过code列定位并更新数据，不先查询到内存
                        await _context.subordinate2
                             .Where(c => c.code == productItems[0].code && c.station_code == productItems[0].station_number)
                             .ExecuteUpdateAsync(setters => setters
                                 .SetProperty(item => item.process_data, JsonConvert.SerializeObject(paramData, Newtonsoft.Json.Formatting.Indented))
                                  .SetProperty(item => item.process_status, 1)
                                   .SetProperty(item => item.end_time, enddateTime));//OK标识写入


                        if (materialslist.Count > 0)
                        {
                            // 批量添加到数据库上下文
                            _context.individual_materials.AddRange(materialslist);
                            // 一次性提交所有新增
                            //await _context.SaveChangesAsync();
                        }
                        break;
                    case "subordinate3":
                        if (request.processedMode != "1")
                        {
                            // 直接通过code列定位并更新数据，不先查询到内存
                            if (!Abool)
                            {
                                await _context.birthProcessInfo
                               .Where(c => c.code == productItems[0].code)
                               .ExecuteUpdateAsync(setters => setters
                                   .SetProperty(item => item.status, 4)
                                   .SetProperty(item => item.end_time, enddateTime));//已完成标识写入
                            }
                            else
                            {
                                await _context.birthProcessInfo
                                .Where(c => c.code == productItems[0].code)
                                .ExecuteUpdateAsync(setters => setters
                                    .SetProperty(item => item.status, 2));//OK标识写入
                            }
                        }

                        // 直接通过code列定位并更新数据，不先查询到内存
                        await _context.subordinate3
                             .Where(c => c.code == productItems[0].code && c.station_code == productItems[0].station_number)
                             .ExecuteUpdateAsync(setters => setters
                                 .SetProperty(item => item.process_data, JsonConvert.SerializeObject(paramData, Newtonsoft.Json.Formatting.Indented))
                                  .SetProperty(item => item.process_status, 1)
                                   .SetProperty(item => item.end_time, enddateTime));//OK标识写入


                        if (materialslist.Count > 0)
                        {
                            // 批量添加到数据库上下文
                            _context.individual_materials.AddRange(materialslist);
                            // 一次性提交所有新增
                            //await _context.SaveChangesAsync();
                        }
                        break;
                    default:
                        break;
                }

                //存储过站数据
                var newModuleDataList = result;
                // 添加到数据库上下文
                _context.stopover_data_table.AddRange(newModuleDataList);
                // 保存到数据库
                await _context.SaveChangesAsync();

                //日志写入
                await _logService.CompleteLogAsync(log, new
                {
                    code = 200,
                    data = new { },
                    message = "出站成功",
                    timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                });
                return Ok(new
                {
                    code = 200,
                    data = new { },
                    message = "出站成功",
                    timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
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
                //日志写入
                await _logService.CompleteLogAsync(log, new
                {
                    code = 500,
                    message = "处理失败：" + errorMessage,
                });
                return StatusCode(500, new
                {
                    code = 500,
                    message = "处理失败：" + errorMessage,
                    error = errorMessage  // 这里会显示具体原因，如字段超长、约束冲突等
                });
            }
        }

        /// <summary>
        /// 首件出站
        /// </summary>
        /// <param name="request">查询参数（包含code和type）</param>
        /// <returns>返回步骤列表、处理数据、当前步骤索引和总步骤数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="400">参数错误（code或type为空）</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> firstoutbound([FromBody] firstoutboundRequest request)
        {
            // 初始化日志
            var log = _logService.InitLog("firstoutbound", request, HttpContext);

            try
            {

                // 获取工序列表
                var processItems = await _context.process_info
                    .Where(c => c.wk_cd == request.deviceCode)
                    .ToListAsync();

                if (!processItems.Any())
                {
                    //日志写入
                    await _logService.CompleteLogAsync(log, new { code = 400, message = $"未找到【{request.deviceCode}】在mes上的配置" });
                    return NotFound(new { code = 400, message = $"未找到【{request.deviceCode}】在mes上的配置" });
                }

                // 获取工单列表
                var workItems = await _context.work_order_info
                    .Where(c => c.work_type == processItems[0].process_type && c.status == 2)
                    .ToListAsync();

                if (!workItems.Any())
                {
                    //日志写入
                    await _logService.CompleteLogAsync(log, new { code = 400, message = "未找到进行中的工单信息，或当前工单生产数量已达标" });
                    return NotFound(new { code = 400, message = "未找到进行中的工单信息，或当前工单生产数量已达标" });
                }

                // 获取首件配置列表
                var recipeItems = await _context.first_piece
                    .Where(c => c.formula_number == workItems[0].firstrecipe)
                    .ToListAsync();
                if (!recipeItems.Any())
                { //日志写入
                    await _logService.CompleteLogAsync(log, new { code = 400, message = "未找到符合条件的首件配置" });
                    return NotFound(new { code = 400, message = "未找到符合条件的首件配置" });
                }

                bool Tbool = false;
                bool Abool = false;// 判断是否是最后一个工序
                JArray jArray1 = JArray.Parse(recipeItems[0].formula_data);//这里面是一个配方里面的参数
                JArray jArraymaterial = JArray.Parse(recipeItems[0].material_data);//这里面是一个配方里面的物料
                JArray TestArray = new JArray();

                // 筛选出selecting_processes为"OCV测试"的元素，并创建新的JArray
                TestArray = new JArray(
                   jArray1.Where(item =>
                       item["selecting_processes"] != null &&
                       item["selecting_processes"].ToString() == processItems[0].wk_nm
                   )
               );

                JArray materialArray = new JArray(jArraymaterial.Where(item => item["selecting_processes"] != null && item["selecting_processes"].ToString() == processItems[0].wk_nm));

                DateTime dateTime = DateTime.Now;
                List<Individual_materials> materialslist = new List<Individual_materials>();//存储物料信息
                StringBuilder csInfo = new StringBuilder(10240);//数据可能比较长，所以先定义字符串长度
                List<JObject> paramData = new List<JObject>();//专门存储处理完的上传参数项;
                List<Firstpieceof_data> result = new List<Firstpieceof_data>();//存储过站数据
                bool Judgment = false;//判断参数是否上传
                bool Judgmentmaterial = false;//判断物料是否上传
                bool ParamUltra = false;//参数超限标记

                //有物料上传的时候才获取物料列表
                if (jArraymaterial.Count > 0)
                {
                    // 获取物料列表
                    var materialItems = await _context.bom_info.ToListAsync();
                    if (!materialItems.Any())
                    {
                        //日志写入
                        await _logService.CompleteLogAsync(log, new { code = 400, message = "BOM未配置物料信息" });
                        return NotFound(new { code = 400, message = "BOM未配置物料信息" });
                    }

                    //物料检索
                    foreach (var itemp in materialArray)
                    {
                        //获取物料列表
                        Bom_info? bomInfo = materialItems.FirstOrDefault(item => item.materialName == itemp["material"].ToString());
                        if (bomInfo == null)
                        {
                            //日志写入
                            await _logService.CompleteLogAsync(log, new { code = 400, message = $"物料：【{itemp["material"]}】未在mes上配置BOM表中存在" });
                            return BadRequest(new { code = 400, message = $"物料：【{itemp["material"]}】未在mes上配置BOM表中存在" });
                        }


                        var firstMatch = request.materials.FirstOrDefault(item => item.scanNumber == itemp["order"].ToString());
                        if (firstMatch == null)
                        {
                            if (itemp["verification"].ToString() == "0")//1是开启校验，0是不开启校验,不开校验默认不上传
                                continue;
                            csInfo.Append($"物料：【{itemp["material"]}】未上传，");
                            Judgmentmaterial = true;
                            continue;
                        }

                        //校验规则
                        if (bomInfo.materialName != firstMatch.materialName || bomInfo.materialCode != firstMatch.materialCode)
                        {
                            //日志写入
                            await _logService.CompleteLogAsync(log, new { code = 400, message = $"物料：【{itemp["material"]}】，物料编码或名称与需要上传的物料不符" });

                            return BadRequest(new { code = 400, message = $"物料：【{itemp["material"]}】，物料编码或名称与需要上传的物料不符" });
                        }

                        //校验规则
                        if (!function.IsMatch(bomInfo.rule, firstMatch.materialSn))
                        {
                            //日志写入
                            await _logService.CompleteLogAsync(log, new { code = 400, message = $"物料：【{itemp["material"]}】，条码：【{firstMatch.materialSn}】规则校验失败" });

                            return BadRequest(new { code = 400, message = $"物料：【{itemp["material"]}】，条码：【{firstMatch.materialSn}】规则校验失败" });
                        }

                        Individual_materials individual_Materials = new Individual_materials();
                        individual_Materials.materialSn = firstMatch.materialSn;
                        individual_Materials.SNcode = request.productSn;
                        individual_Materials.materialName = bomInfo.materialName;
                        individual_Materials.materialCode = bomInfo.materialCode;
                        individual_Materials.create_time = DateTime.Now;
                        individual_Materials.deviceCode = request.deviceCode;
                        individual_Materials.type = processItems[0].process_type;


                        if (materialslist.Any(item => item.materialSn == individual_Materials.materialSn))
                        {
                            //日志写入
                            await _logService.CompleteLogAsync(log, new { code = 400, message = $"物料：【{itemp["material"]}】，上传参数中出现重复" });

                            return BadRequest(new { code = 400, message = $"物料：【{itemp["material"]}】，上传参数中出现重复" });
                        }

                        materialslist.Add(individual_Materials);

                    }
                    if (Judgmentmaterial)//物料未上传，不锁包
                    {
                        //日志写入
                        await _logService.CompleteLogAsync(log, new { code = 400, message = csInfo.ToString() });
                        return BadRequest(new { code = 400, message = csInfo.ToString() });
                    }

                }

                //参数检索
                foreach (var itemp in TestArray)
                {
                    //（如果有多个相同参数只返回第一个）
                    var firstMatch = request.Params.FirstOrDefault(item => item.paramCode == itemp["parameter_code"].ToString());
                    if (firstMatch == null)
                    {
                        if (itemp["verification"].ToString() == "0")//1是开启校验，0是不开启校验,不开校验默认不上传
                            continue;
                        csInfo.Append($"参数项：【{itemp["parameter_name"]}】未上传，");
                        Judgment = true;
                        continue;
                    }

                    if (Judgment)//如果有一个参数未上传，就不处理后面的数据了，把所有数据都循环完，然后看看还有没有没上传的
                        continue;

                    JObject valuePairs = JObject.Parse(itemp.ToString());
                    valuePairs["parameter_value"] = firstMatch.paramValue.ToString();
                    valuePairs["paramResult"] = "1";//1OK
                    valuePairs["code"] = request.productSn;
                    valuePairs["Devicecode"] = request.deviceCode;
                    valuePairs["Work"] = workItems[0].order_code;
                    valuePairs["create_time"] = dateTime;
                    valuePairs.Remove("id"); // 直接删除id字段
                    paramData.Add(valuePairs);

                    if (itemp["verification"].ToString() == "1")//1是开启校验，0是不开启校验
                    {
                        // 上限判断
                        if (Convert.ToSingle(firstMatch.paramValue) > Convert.ToSingle(itemp["parameter_upper"]))
                        {
                            csInfo.Append($"【参数项：【{itemp["parameter_name"]}】超上限，上限范围：{itemp["parameter_upper"]}】");
                            ParamUltra = true;
                            valuePairs["paramResult"] = "0";//NG
                            var paramitem2 = valuePairs.ToObject<Firstpieceof_data>();
                            result.Add(paramitem2);
                            continue;
                        }

                        // 下限判断
                        if (Convert.ToSingle(firstMatch.paramValue) < Convert.ToSingle(itemp["parameter_lower"]))
                        {
                            csInfo.Append($"【参数项：【{itemp["parameter_name"]}】超下限，下限范围：{itemp["parameter_lower"]}】");
                            ParamUltra = true;
                            valuePairs["paramResult"] = "0";//NG
                            var paramitem3 = valuePairs.ToObject<Firstpieceof_data>();
                            result.Add(paramitem3);
                            continue;
                        }
                    }

                    var paramitem = valuePairs.ToObject<Firstpieceof_data>();
                    result.Add(paramitem);
                }

                if (Judgment)//参数项未上传，不锁包
                {
                    //日志写入
                    await _logService.CompleteLogAsync(log, new { code = 400, message = csInfo.ToString() });
                    return BadRequest(new { code = 400, message = csInfo.ToString() });
                }

                if (ParamUltra)//参数超限，锁包
                {
                    //存储过站数据
                    var newDataList = result;
                    // 添加到数据库上下文
                    _context.firstpieceof_data.AddRange(newDataList);
                    // 保存到数据库
                    await _context.SaveChangesAsync();
                    //日志写入
                    await _logService.CompleteLogAsync(log, new { code = 400, message = csInfo.ToString() + "首件数据上传校验失败" });
                    return BadRequest(new { code = 400, message = csInfo.ToString() + "首件数据上传校验失败" });

                }

                //存储过站数据
                var newModuleDataList = result;
                // 添加到数据库上下文
                _context.firstpieceof_data.AddRange(newModuleDataList);
                // 保存到数据库
                await _context.SaveChangesAsync();

                //日志写入
                await _logService.CompleteLogAsync(log, new
                {
                    code = 200,
                    data = new { },
                    message = "首件数据上传成功",
                    timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                });
                return Ok(new
                {
                    code = 200,
                    data = new { },
                    message = "首件数据上传成功",
                    timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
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
                //日志写入
                await _logService.CompleteLogAsync(log, new
                {
                    code = 500,
                    message = "处理失败：" + errorMessage,
                });
                return StatusCode(500, new
                {
                    code = 500,
                    message = "处理失败：" + errorMessage,
                    error = errorMessage  // 这里会显示具体原因，如字段超长、约束冲突等
                });
            }
        }

        /// <summary>
        /// 物料校验
        /// </summary>
        /// <param name="request">查询参数（包含code和type）</param>
        /// <returns>返回步骤列表、处理数据、当前步骤索引和总步骤数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="400">参数错误（code或type为空）</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> scanCodeCheck([FromBody] scanCodeCheckRequest request)
        {
            // 初始化日志
            var log = _logService.InitLog("scanCodeCheck", request, HttpContext);

            try
            {

                //批次物料不需要判断是否已绑定
                if (request.materialtype != "batch")
                {
                    // 获取产品是否已绑定信息
                    var materialbinding = await _context.individual_materials
                        .Where(c => c.materialSn == request.productSn)
                        .ToListAsync();

                    if (materialbinding.Any())
                    {
                        //日志写入
                        await _logService.CompleteLogAsync(log, new { code = 400, message = $"条码：【{request.productSn}】已在产品：【{materialbinding[0].SNcode}】中绑定", timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") });
                        return BadRequest(new { code = 400, message = $"条码：【{request.productSn}】已在产品：【{materialbinding[0].SNcode}】中绑定", timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") });
                    }

                }

                // 获取物料列表
                var materialItems = await _context.bom_info.ToListAsync();
                Bom_info? bomInfo = materialItems.FirstOrDefault(item => item.materialName == request.materialName);
                if (!materialItems.Any())
                {  //日志写入
                    await _logService.CompleteLogAsync(log, new { code = 400, message = "未找到符合条件的物料信息" });
                    return NotFound(new { code = 400, message = "未找到符合条件的物料信息" });
                }

                //校验规则
                if (!function.IsMatch(bomInfo.rule, request.productSn))
                {
                    //日志写入
                    await _logService.CompleteLogAsync(log, new { code = 400, message = $"物料：【{bomInfo.materialName}】，条码：【{request.productSn}】规则校验失败", timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") });
                    return BadRequest(new { code = 400, message = $"物料：【{bomInfo.materialName}】，条码：【{request.productSn}】规则校验失败", timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") });
                }

                switch (request.materialtype)
                {

                    //产品
                    case "product":
                        // 获取产品过程信息
                        var productItems = await _context.birthProcessInfo
                            .Where(c => c.code == request.productSn)
                            .ToListAsync();

                        if (!productItems.Any())
                        {
                            //日志写入
                            await _logService.CompleteLogAsync(log, new { code = 400, message = $"校验未找到【{request.productSn}】在mes上的过程数据", timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") });
                            return NotFound(new { code = 400, message = $"校验未找到【{request.productSn}】在mes上的过程数据", timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") });
                        }


                        if (productItems[0].status == 4)
                        {
                            //日志写入
                            await _logService.CompleteLogAsync(log, new
                            {
                                code = 200,
                                data = new
                                {
                                    materialName = bomInfo.materialName,
                                    materialCode = bomInfo.materialCode
                                },
                                message = $"校验成功",
                                timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                            });
                            return Ok(new
                            {
                                code = 200,
                                data = new
                                {
                                    materialName = bomInfo.materialName,
                                    materialCode = bomInfo.materialCode,
                                },
                                message = $"校验成功",
                                timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                            });
                        }
                        else
                        {
                            //日志写入
                            await _logService.CompleteLogAsync(log, new { code = 400, message = $"产品加工未完成，无法将其与其他产品绑定", timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") });
                            return NotFound(new { code = 400, message = $"产品加工未完成，无法将其与其他产品绑定", timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") });
                        }


                    //个体和批次料会走这里
                    default:

                        //日志写入
                        await _logService.CompleteLogAsync(log, new
                        {
                            code = 200,
                            data = new
                            {
                                materialName = bomInfo.materialName,
                                materialCode = bomInfo.materialCode,
                            },
                            message = $"校验成功",
                            timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                        });
                        return Ok(new
                        {
                            code = 200,
                            data = new
                            {
                                materialName = bomInfo.materialName,
                                materialCode = bomInfo.materialCode,
                            },
                            message = $"校验成功",
                            timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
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
                //日志写入
                await _logService.CompleteLogAsync(log, new
                {
                    code = 500,
                    message = "处理失败：" + errorMessage,
                });
                return StatusCode(500, new
                {
                    code = 500,
                    message = "处理失败：" + errorMessage,
                    error = errorMessage  // 这里会显示具体原因，如字段超长、约束冲突等
                });
            }
        }

        /// <summary>
        /// 设备状态上传
        /// </summary>
        /// <param name="request">查询参数（包含code和type）</param>
        /// <returns>返回步骤列表、处理数据、当前步骤索引和总步骤数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="400">参数错误（code或type为空）</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> deviceStatus([FromBody] deviceStatusRequest request)
        {
            // 初始化日志
            var log = _logService.InitLog("deviceStatus", request, HttpContext);

            try
            {

                // 获取工序列表
                var processItems = await _context.process_info
                    .Where(c => c.wk_cd == request.deviceCode)
                    .ToListAsync();

                if (!processItems.Any())
                {
                    //日志写入
                    await _logService.CompleteLogAsync(log, new { code = 400, message = $"未找到【{request.deviceCode}】在mes上的配置" });
                    return NotFound(new { code = 400, message = $"未找到【{request.deviceCode}】在mes上的配置" });
                }


                // 先查询是否存在相同的数据
                var itemsToUpdate = await _context.equipment_status
                    .Where(c => c.deviceCode == request.deviceCode)
                    .ToListAsync();

                if (!itemsToUpdate.Any())//不存在设备编号就创建
                {
                    var newModuleDataList = new List<Equipment_status>
                        {
                          new Equipment_status
                          {
                            deviceCode  = request.deviceCode,
                            deviceName =processItems[0].wk_nm,
                            deviceStatus =request.deviceStatus,
                            heartbeat ="0",
                            user = request.user,
                            create_time = DateTime.Now,
                            down_time = 0,
                            down_lock = 0
                          },
                        };
                    // 添加到数据库上下文
                    _context.equipment_status.AddRange(newModuleDataList);
                    // 保存到数据库
                    await _context.SaveChangesAsync();

                }
                else//存在设备编号就修改
                {
                    if (request.deviceStatus == "5" && itemsToUpdate[0].deviceStatus != "5")
                    {
                        // 计算时间差（TimeSpan）
                        TimeSpan timeDiff = DateTime.Now - itemsToUpdate[0].create_time;

                        // 转换为分钟（小数，如 1.5 分钟 = 1分30秒）
                        double minutesDiff = timeDiff.TotalMinutes;

                        // 转换为整数分钟（向下取整，如 1.9 分钟 → 1 分钟）
                        int minutesDiffInt = (int)timeDiff.TotalMinutes;

                        // 四舍五入（如 1.5 → 2，1.4 → 1）
                        int minutesDiffRound = (int)Math.Round(timeDiff.TotalMinutes);

                        // 执行修改操作
                        foreach (var item in itemsToUpdate)
                        {
                            item.deviceCode = request.deviceCode;
                            item.deviceName = processItems[0].wk_nm;
                            item.deviceStatus = request.deviceStatus;
                            item.user = request.user;
                            item.create_time = DateTime.Now;
                            item.down_time = minutesDiffRound + itemsToUpdate[0].down_time;
                        }
                    }
                    else
                    {
                        // 执行修改操作
                        foreach (var item in itemsToUpdate)
                        {
                            item.deviceCode = request.deviceCode;
                            item.deviceName = processItems[0].wk_nm;
                            item.deviceStatus = request.deviceStatus;
                            item.user = request.user;
                            item.create_time = DateTime.Now;
                        }
                    }

                    // 保存更改
                    int index = await _context.SaveChangesAsync(); // 返回受影响的行数
                }

                //日志写入
                await _logService.CompleteLogAsync(log, new
                {
                    code = 200,
                    message = "状态上传成功",
                    timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                });
                // 构造返回数据（使用更清晰的结构）
                return Ok(new
                {
                    code = 200,
                    message = "状态上传成功",
                    timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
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
                //日志写入
                await _logService.CompleteLogAsync(log, new
                {
                    code = 500,
                    message = "处理失败：" + errorMessage,
                });
                return StatusCode(500, new
                {
                    code = 500,
                    message = "处理失败：" + errorMessage,
                });
            }
        }

        /// <summary>
        /// 设备报警上传
        /// </summary>
        /// <param name="request">查询参数（包含code和type）</param>
        /// <returns>返回步骤列表、处理数据、当前步骤索引和总步骤数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="400">参数错误（code或type为空）</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> deviceAlarm([FromBody] deviceAlarmRequest request)
        {
            // 初始化日志
            var log = _logService.InitLog("deviceAlarm", request, HttpContext);
            try
            {

                // 获取工序列表
                var processItems = await _context.process_info
                    .Where(c => c.wk_cd == request.deviceCode)
                    .ToListAsync();

                if (!processItems.Any())
                {
                    //日志写入
                    await _logService.CompleteLogAsync(log, new { code = 400, message = $"未找到【{request.deviceCode}】在mes上的配置" });
                    return NotFound(new { code = 400, message = $"未找到【{request.deviceCode}】在mes上的配置" });
                }


                // 先查询是否存在相同的数据
                var newModuleDataList = new List<Equipment_alarm>
                        {
                          new Equipment_alarm
                          {
                            deviceCode  = request.deviceCode,
                            deviceName =processItems[0].wk_nm,
                            alarmStatus =request.alarmStatus,
                            alarmMsg = request.alarmMsg,
                            user = request.user,
                            create_time = DateTime.Now,

                          },
                        };
                // 添加到数据库上下文
                _context.equipment_alarm.AddRange(newModuleDataList);
                // 保存到数据库
                await _context.SaveChangesAsync();

                //日志写入
                await _logService.CompleteLogAsync(log, new
                {
                    code = 200,
                    message = "设备报警上传成功",
                    timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                });
                // 构造返回数据（使用更清晰的结构）
                return Ok(new
                {
                    code = 200,
                    message = "设备报警上传成功",
                    timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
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
                //日志写入
                await _logService.CompleteLogAsync(log, new
                {
                    code = 500,
                    message = "处理失败：" + errorMessage,
                });
                return StatusCode(500, new
                {
                    code = 500,
                    message = "处理失败：" + errorMessage,
                });
            }
        }

        /// <summary>
        /// 托盘绑定/解绑
        /// </summary>
        /// <param name="request">查询参数（包含code和type）</param>
        /// <returns>返回步骤列表、处理数据、当前步骤索引和总步骤数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="400">参数错误（code或type为空）</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> Palletset([FromBody] PalletsetRequest request)
        {
            // 初始化日志
            var log = _logService.InitLog("Palletset", request, HttpContext);

            try
            {
                // 获取工序列表
                var processItems = await _context.pallet_binding
                    .Where(c => c.traycode == request.trayCode)
                    .ToListAsync();
                switch (request.status)
                {
                    case "0":
                        if (!processItems.Any())
                        {
                            //日志写入
                            await _logService.CompleteLogAsync(log, new { code = 400, message = $"托盘【{request.trayCode}】未被绑定，无需解绑" });
                            return NotFound(new { code = 400, message = $"托盘【{request.trayCode}】未被绑定，无需解绑" });
                        }
                        int deletedCount = await _context.pallet_binding
                          .Where(c => c.traycode == request.trayCode)
                          .ExecuteDeleteAsync();
                        //日志写入
                        await _logService.CompleteLogAsync(log, new
                        {
                            code = 200,
                            message = "托盘解绑成功",
                            timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                        });
                        return Ok(new
                        {
                            code = 200,
                            message = "托盘解绑成功",
                            timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                        });
                    case "1":
                        if (processItems.Any())
                        {
                            //日志写入
                            await _logService.CompleteLogAsync(log, new { code = 400, message = $"托盘【{request.trayCode}】已被绑定" });
                            return NotFound(new { code = 400, message = $"托盘【{request.trayCode}】已被绑定" });
                        }
                        var newModuleDataList = new List<Pallet_binding>
                        {
                          new Pallet_binding
                          {
                            code  = request.productSn,
                            traycode =request.trayCode,
                            deviceCode =request.deviceCode,
                             user =request.user,
                            create_time = DateTime.Now,

                          },
                        };
                        // 添加到数据库上下文
                        _context.pallet_binding.AddRange(newModuleDataList);
                        // 保存到数据库
                        await _context.SaveChangesAsync();
                        //日志写入
                        await _logService.CompleteLogAsync(log, new
                        {
                            code = 200,
                            message = "托盘绑定成功",
                            timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                        });
                        // 构造返回数据（使用更清晰的结构）
                        return Ok(new
                        {
                            code = 200,
                            message = "托盘绑定成功",
                            timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                        });
                    default: return NotFound(new { code = 400, message = $"请求参数错误" }); ;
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
                //日志写入
                await _logService.CompleteLogAsync(log, new
                {
                    code = 500,
                    message = "处理失败：" + errorMessage,
                });
                return StatusCode(500, new
                {
                    code = 500,
                    message = "处理失败：" + errorMessage,
                });
            }
        }

        /// <summary>
        /// 电芯出厂数据获取
        /// </summary>
        /// <param name="request">查询参数（包含code和type）</param>
        /// <returns>返回步骤列表、处理数据、当前步骤索引和总步骤数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="400">参数错误（code或type为空）</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> CelldataGet([FromBody] Cell_factory_dataRequest request)
        {
            // 初始化日志
            var log = _logService.InitLog("CelldataGet", request, HttpContext);

            try
            {
                // 获取工序列表
                var processItems = await _context.cell_factory_data
                    .Where(c => c.code == request.productSn)
                    .ToListAsync();
                if (processItems.Any())
                {

                    //日志写入
                    await _logService.CompleteLogAsync(log, new
                    {
                        code = 200,
                        data = processItems[0],
                        message = "电芯出厂数据获取成功",
                        timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                    });
                    return Ok(new
                    {
                        code = 200,
                        data = processItems[0],
                        message = "电芯出厂数据获取成功",
                        timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                    });
                }
                else
                {
                    //日志写入
                    await _logService.CompleteLogAsync(log, new
                    {
                        code = 400,
                        data = new { },
                        message = $"电芯出厂数据获取失败，未查询到电芯码【{request.productSn}】的出厂数据，请在MES检查是否已导入该电芯",
                        timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                    });
                    return NotFound(new
                    {
                        code = 400,
                        data = new { },
                        message = $"电芯出厂数据获取失败，未查询到电芯码【{request.productSn}】的出厂数据，请在MES检查是否已导入该电芯",
                        timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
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
                //日志写入
                await _logService.CompleteLogAsync(log, new
                {
                    code = 500,
                    message = "处理失败：" + errorMessage,
                });
                return StatusCode(500, new
                {
                    code = 500,
                    message = "处理失败：" + errorMessage,
                });
            }
        }

        /// <summary>
        /// 托盘码获取产品条码
        /// </summary>
        /// <param name="request">查询参数（包含code和type）</param>
        /// <returns>返回步骤列表、处理数据、当前步骤索引和总步骤数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="400">参数错误（code或type为空）</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> Getproduct([FromBody] GetproductRequest request)
        {
            // 初始化日志
            var log = _logService.InitLog("Getproduct", request, HttpContext);

            try
            {
                // 获取数据
                var processItems = await _context.pallet_binding
                    .Where(c => c.traycode == request.trayCode)
                    .ToListAsync();
                if (!processItems.Any())
                {
                    //日志写入
                    await _logService.CompleteLogAsync(log, new { code = 400, message = $"托盘【{request.trayCode}】未被绑定" });
                    return NotFound(new { code = 400, message = $"托盘【{request.trayCode}】未被绑定" });
                }
                else
                {
                    //日志写入
                    await _logService.CompleteLogAsync(log, new
                    {
                        code = 200,
                        data = new { productSn = processItems[0].code },
                        message = "托盘码获取产品条码成功",
                        timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                    });
                    return Ok(new
                    {
                        code = 200,
                        data = new { productSn = processItems[0].code },
                        message = "托盘码获取产品条码成功",
                        timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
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
                //日志写入
                await _logService.CompleteLogAsync(log, new
                {
                    code = 500,
                    message = "处理失败：" + errorMessage,
                });
                return StatusCode(500, new
                {
                    code = 500,
                    message = "处理失败：" + errorMessage,
                });
            }
        }

        /// <summary>
        /// 设备心跳上传
        /// </summary>
        /// <param name="request">查询参数（包含code和type）</param>
        /// <returns>返回步骤列表、处理数据、当前步骤索引和总步骤数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="400">参数错误（code或type为空）</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> deviceHeartBeat([FromBody] deviceHeartBeatRequest request)
        {
            // 初始化日志
            var log = _logService.InitLog("deviceHeartBeat", request, HttpContext);

            try
            {
                // 获取设备状态列表
                var processItems = await _context.equipment_status
                    .Where(c => c.deviceCode == request.deviceCode)
                    .ToListAsync();

                if (!processItems.Any())
                {
                    //日志写入
                    await _logService.CompleteLogAsync(log, new { code = 400, message = $"未找到【{request.deviceCode}】在mes上的配置" });
                    return NotFound(new { code = 400, message = $"未找到【{request.deviceCode}】在mes上的配置" });
                }

                // 先查询是否存在相同的数据
                var itemsToUpdate = await _context.equipment_status
                    .Where(c => c.deviceCode == request.deviceCode)
                    .ToListAsync();

                // 执行修改操作
                foreach (var item in itemsToUpdate)
                {
                    item.heartbeat = request.isOnline;
                }

                // 保存更改
                int index = await _context.SaveChangesAsync(); // 返回受影响的行数


                //日志写入
                await _logService.CompleteLogAsync(log, new
                {
                    code = 200,
                    message = "心跳上传成功",
                    timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                });
                // 构造返回数据（使用更清晰的结构）
                return Ok(new
                {
                    code = 200,
                    message = "心跳上传成功",
                    timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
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
                //日志写入
                await _logService.CompleteLogAsync(log, new
                {
                    code = 500,
                    message = "处理失败：" + errorMessage,
                });
                return StatusCode(500, new
                {
                    code = 500,
                    message = "处理失败：" + errorMessage,
                });
            }
        }

        /// <summary>
        /// 获取服务器时间
        /// </summary>
        /// <param name="request">查询参数（包含code和type）</param>
        /// <returns>返回步骤列表、处理数据、当前步骤索引和总步骤数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="400">参数错误（code或type为空）</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> getServerDateTime([FromBody] getServerDateTimeRequest request)
        {
            // 初始化日志
            var log = _logService.InitLog("getServerDateTime", request, HttpContext);

            try
            {

                //日志写入
                await _logService.CompleteLogAsync(log, new
                {
                    code = 200,
                    message = "获取服务器时间成功",
                    timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                });
                // 构造返回数据（使用更清晰的结构）
                return Ok(new
                {
                    code = 200,
                    message = "获取服务器时间成功",
                    timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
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
                //日志写入
                await _logService.CompleteLogAsync(log, new
                {
                    code = 500,
                    message = "处理失败：" + errorMessage,
                });
                return StatusCode(500, new
                {
                    code = 500,
                    message = "处理失败：" + errorMessage,
                });
            }
        }

        /// <summary>
        /// 获取产品唯一编码
        /// </summary>
        /// <param name="request">查询参数（包含code和type）</param>
        /// <returns>返回步骤列表、处理数据、当前步骤索引和总步骤数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="400">参数错误（code或type为空）</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> getProductSn([FromBody] getProductSnRequest request)
        {
            // 初始化日志
            var log = _logService.InitLog("getProductSn", request, HttpContext);

            try
            {

                // 获取工序列表
                var processItems = await _context.process_info
                    .Where(c => c.wk_cd == request.deviceCode)
                    .ToListAsync();

                if (!processItems.Any())
                {
                    //日志写入
                    await _logService.CompleteLogAsync(log, new { code = 400, message = $"未找到【{request.deviceCode}】在mes上的配置" });
                    return NotFound(new { code = 400, message = $"未找到【{request.deviceCode}】在mes上的配置" });
                }

                // 获取工单列表
                var workItems = await _context.work_order_info
                    .Where(c => c.work_type == processItems[0].process_type && c.status == 2)
                    .ToListAsync();

                if (!workItems.Any())
                {
                    //日志写入
                    await _logService.CompleteLogAsync(log, new { code = 400, message = "未找到进行中的工单信息，或当前工单生产数量已达标" });
                    return NotFound(new { code = 400, message = "未找到进行中的工单信息，或当前工单生产数量已达标" });
                }

                // 获取条码列表
                var barcodeItems = await _context.barcode_management
                    .Where(c => c.code_type == workItems[0].work_type)
                    .ToListAsync();
                if (!barcodeItems.Any())
                {
                    //日志写入
                    await _logService.CompleteLogAsync(log, new { code = 400, message = "未找到符合条件的条码信息" });
                    return NotFound(new { code = 400, message = "未找到符合条件的条码信息" });
                }

                string Fixedcode = barcodeItems[0].code.Substring(0, 6);//固定代码1
                string Datecode = barcodeItems[0].code.Substring(6, 3);//日期代码
                string Fixedcode2 = barcodeItems[0].code.Substring(9, 12);//固定代码2
                string Streamcode = barcodeItems[0].code.Substring(21, 4);//流水号

                //模组需要分AB，追溯上传
                if(workItems[0].work_type== "model")
                {
                    Fixedcode2 = barcodeItems[0].code.Substring(9, 11) + request.bartype;
                }


                // 初始化映射字典（沿用之前的键值对定义）
                var yearDict = new Dictionary<string, string>
               {
            {"2025", "F"}, {"2026", "G"}, {"2027", "H"}, {"2028", "J"}, {"2029", "K"},
            {"2030", "L"}, {"2031", "M"}, {"2032", "N"}, {"2033", "P"}, {"2034", "R"},
            {"2035", "S"}, {"2036", "T"}
                };

                var monthDict = new Dictionary<string, string>
               {
            {"1", "1"}, {"2", "2"}, {"3", "3"}, {"4", "4"}, {"5", "5"}, {"6", "6"},
            {"7", "7"}, {"8", "8"}, {"9", "9"}, {"10", "A"}, {"11", "B"}, {"12", "C"}
              };

                var dayDict = new Dictionary<string, string>
                {
            {"1", "1"}, {"2", "2"}, {"3", "3"}, {"4", "4"}, {"5", "5"}, {"6", "6"},
            {"7", "7"}, {"8", "8"}, {"9", "9"}, {"10", "A"}, {"11", "B"}, {"12", "C"},
            {"13", "D"}, {"14", "E"}, {"15", "F"}, {"16", "G"}, {"17", "H"}, {"18", "J"},
            {"19", "K"}, {"20", "L"}, {"21", "M"}, {"22", "N"}, {"23", "P"}, {"24", "R"},
            {"25", "S"}, {"26", "T"}, {"27", "V"}, {"28", "W"}, {"29", "X"}, {"30", "Y"},
            {"31", "0"}
               };


                // 获取当前时间（年、月、日）
                DateTime now = DateTime.Now;
                string currentYear = now.Year.ToString();   // 如："2025"
                string currentMonth = now.Month.ToString(); // 如："10"
                string currentDay = now.Day.ToString();     // 如："28"

                // 查询对应字符（带容错处理，避免键不存在）
                string yearChar = yearDict.TryGetValue(currentYear, out var y) ? y : "?";
                string monthChar = monthDict.TryGetValue(currentMonth, out var m) ? m : "?";
                string dayChar = dayDict.TryGetValue(currentDay, out var d) ? d : "?";
                string date = yearChar + monthChar + dayChar;
                if (Datecode != date)
                    Streamcode = "0001";
                else
                    Streamcode = (int.Parse(Streamcode) + 1).ToString("0000");

                string Generatebarcode = Fixedcode + date+ Fixedcode2 + Streamcode;

                barcodeItems[0].code = Generatebarcode;//更新

                // 保存到数据库
                await _context.SaveChangesAsync();

                //日志写入
                await _logService.CompleteLogAsync(log, new
                {
                    code = 200,
                    data = new
                    {
                        productSn = Generatebarcode,
                        productType = barcodeItems[0].code_type,
                        productName = barcodeItems[0].codeName
                    },
                    message = "获取产品唯一编码成功",
                    timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                });
                // 构造返回数据（使用更清晰的结构）
                return Ok(new
                {
                    code = 200,
                    data = new
                    {
                        productSn = Generatebarcode,
                        productType = barcodeItems[0].code_type,
                        productName = barcodeItems[0].codeName
                    },
                    message = "获取产品唯一编码成功",
                    timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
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
                //日志写入
                await _logService.CompleteLogAsync(log, new
                {
                    code = 500,
                    message = "处理失败：" + errorMessage,
                });
                return StatusCode(500, new
                {
                    code = 500,
                    message = "处理失败：" + errorMessage,
                    error = errorMessage  // 这里会显示具体原因，如字段超长、约束冲突等
                });
            }
        }

        /// <summary>
        /// 上料托盘记录
        /// </summary>
        /// <param name="request">查询参数（包含code和type）</param>
        /// <returns>返回步骤列表、处理数据、当前步骤索引和总步骤数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="400">参数错误（code或type为空）</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> feedingtray([FromBody] feedingtrayRequest request)
        {
            // 初始化日志
            var log = _logService.InitLog("feedingtray", request, HttpContext);

            try
            {

                // 获取工序列表
                var processItems = await _context.process_info
                    .Where(c => c.wk_cd == request.deviceCode)
                    .ToListAsync();

                if (!processItems.Any())
                {
                    //日志写入
                    await _logService.CompleteLogAsync(log, new { code = 400, message = $"未找到【{request.deviceCode}】在mes上的配置" });
                    return NotFound(new { code = 400, message = $"未找到【{request.deviceCode}】在mes上的配置" });
                }

                var newModuleDataList = new List<Feeding_tray_record>
                        {
                          new Feeding_tray_record
                          {
                            station_name  =processItems[0].wk_nm ,
                            station_code =request.deviceCode,
                            traycode =request.traycode,
                            repair_time = DateTime.Now,

                          },
                        };
                // 添加到数据库上下文
                _context.feeding_tray_record.AddRange(newModuleDataList);
                // 保存到数据库
                await _context.SaveChangesAsync();

                //日志写入
                await _logService.CompleteLogAsync(log, new
                {
                    code = 200,
                    message = "上传成功",
                    timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                });
                // 构造返回数据（使用更清晰的结构）
                return Ok(new
                {
                    code = 200,
                    message = "上传成功",
                    timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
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
                //日志写入
                await _logService.CompleteLogAsync(log, new
                {
                    code = 500,
                    message = "处理失败：" + errorMessage,
                });
                return StatusCode(500, new
                {
                    code = 500,
                    message = "处理失败：" + errorMessage,
                });
            }
        }

        /// <summary>
        /// 电芯码获取模组码
        /// </summary>
        /// <param name="request">查询参数（包含code和type）</param>
        /// <returns>返回步骤列表、处理数据、当前步骤索引和总步骤数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="400">参数错误（code或type为空）</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> cellgetproduct([FromBody] cellgetproductRequest request)
        {
            // 初始化日志
            var log = _logService.InitLog("cellgetproduct", request, HttpContext);

            try
            {

                // 获取产品是否已绑定信息
                var materialbinding = await _context.individual_materials
                    .Where(c => c.materialSn == request.productSn)
                    .ToListAsync();
                if (materialbinding.Any())
                {

                    //日志写入
                    await _logService.CompleteLogAsync(log, new
                    {
                        code = 200,
                        data = new { SN = materialbinding[0].SNcode },
                        message = "电芯码获取模组码成功",
                        timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                    });
                    // 构造返回数据（使用更清晰的结构）
                    return Ok(new
                    {
                        code = 200,
                        data = new { SN = materialbinding[0].SNcode },
                        message = "电芯码获取模组码成功",
                        timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                    });
                }
                else
                {
                    //日志写入
                    await _logService.CompleteLogAsync(log, new { code = 400, message = $"条码：【{request.productSn}】未进行绑定", timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") });
                    return BadRequest(new { code = 400, message = $"条码：【{request.productSn}】未进行绑定", timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") });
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
                //日志写入
                await _logService.CompleteLogAsync(log, new
                {
                    code = 500,
                    message = "处理失败：" + errorMessage,
                });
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
