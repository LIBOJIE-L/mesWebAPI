using DocumentFormat.OpenXml.Office2016.Excel;
using DocumentFormat.OpenXml.Presentation;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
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
    /// 前端查询数据统计
    /// </summary>
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class DatastatisticsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DatastatisticsController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 工序产能查询（无需传入参数，自动统计所有工序的产能数据）
        /// </summary>
        /// <returns>返回各工序的OK/NG数量统计</returns>
        /// <response code="200">查询成功，返回统计数据</response>
        /// <response code="404">工序表无数据</response>
        /// <response code="500">服务器异常</response>
        [HttpGet] // 显式指定路由（可选，避免与其他接口冲突）
        public async Task<IActionResult> ProcessCapacity()
        {
            try
            {
                // 按sort_order正序查询所有工序数据
                var processItems = await _context.process_info.OrderBy(p => p.sort_order).ToListAsync();

                if (!processItems.Any())
                {
                    return NotFound(new { code = 404, message = $"工序表未创建数据" });
                }

                List<object> capacityitems = new List<object>();
                foreach (var item in processItems)
                {

                    if (item.process_type == "cell")
                    {
                        var cellItems = await _context.cell_data
                            .Where(c => c.station_code == item.wk_cd && (c.process_status == 1 || c.process_status == 2))
                            .ToListAsync();

                        // 统计OK的数量
                        int countOK = cellItems.Count(item => item.process_status == 1);

                        // 统计NG的数量
                        int countNG = cellItems.Count(item => item.process_status == 2);

                        capacityitems.Add(new { item.wk_nm, countOK, countNG });

                    }
                    else if (item.process_type == "model")
                    {
                        var cellItems = await _context.module_data
                           .Where(c => c.station_code == item.wk_cd && (c.process_status == 1 || c.process_status == 2))
                           .ToListAsync();

                        // 统计OK的数量
                        int countOK = cellItems.Count(item => item.process_status == 1);

                        // 统计NG的数量
                        int countNG = cellItems.Count(item => item.process_status == 2);

                        capacityitems.Add(new { item.wk_nm, countOK, countNG });
                    }
                    else if (item.process_type == "pack")
                    {
                        var cellItems = await _context.pack_data
                           .Where(c => c.station_code == item.wk_cd && (c.process_status == 1 || c.process_status == 2))
                           .ToListAsync();

                        // 统计OK的数量
                        int countOK = cellItems.Count(item => item.process_status == 1);

                        // 统计NG的数量
                        int countNG = cellItems.Count(item => item.process_status == 2);

                        capacityitems.Add(new { item.wk_nm, countOK, countNG });
                    }
                }

                return Ok(new
                {
                    code = 200,
                    tableData = capacityitems,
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
        /// 设备报警表读取
        /// </summary>
        /// <param name="request">查询参数（包含code和type）</param>
        /// <returns>返回步骤列表、处理数据、当前步骤索引和总步骤数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="400">参数错误（code或type为空）</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> EquipmentalarmTable([FromBody] EqalarmTablegetRequest request)
        {
            try
            {
                // 直接使用实体类的属性
                var query = _context.equipment_alarm.AsQueryable();

                if (!string.IsNullOrEmpty(request.device_number))
                    query = query.Where(c => c.deviceCode == request.device_number);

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
        /// 生产统计展示查询
        /// </summary>
        /// <param name="request">查询参数（支持条码、工单、时间范围和分页）</param>
        /// <returns>返回分页数据和总条数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> Manufacture([FromBody] ManufactureRequest request)
        {
            try
            {
                // 获取工单列表
                var workItems = await _context.work_order_info
                   .Where(c => c.work_type == request.type && c.status == 2)
                   .ToListAsync();

                if (!workItems.Any())
                    return NotFound(new { code = 400, message = "未找到符合条件的工单信息" });

                // 获取工艺流程
                var flowItems = await _context.process_flow
                    .Where(c => c.flow_code == workItems[0].process_route)
                    .ToListAsync();

                if (!flowItems.Any())
                    return NotFound(new { code = 400, message = "未找到符合条件的工艺流程信息" });

                JArray jArray = JArray.Parse(flowItems[0].flowdata);
                if (jArray.Count == 0)
                    return NotFound(new { code = 400, message = "工艺流程未配置工序信息" });

                JObject keyValuePairs = JObject.Parse(jArray[jArray.Count - 1].ToString());

                // 直接使用实体类的属性
                var query = _context.birthProcessInfo.AsQueryable();

                // 1. 提前构造筛选所需的时间（避免在 LINQ 中使用 ToString 转换）
                DateTime today = DateTime.Now.Date; // 获取当前日期（不含时分秒，如 2024-08-26 00:00:00）
                DateTime filterStartTime = DateTime.MinValue; // 初始化筛选起始时间

                // 2. 根据当前小时确定筛选起始时间
                if (DateTime.Now.Hour >= 8 && DateTime.Now.Hour < 20)
                {
                    // 早8点-晚8点：筛选当日 08:00:00 之后的数据
                    filterStartTime = new DateTime(today.Year, today.Month, today.Day, 8, 0, 0);
                }
                else if (DateTime.Now.Hour >= 20)
                {
                    // 晚8点及之后：筛选当日 20:00:00 之后的数据
                    filterStartTime = new DateTime(today.Year, today.Month, today.Day, 20, 0, 0);
                }
                else if (DateTime.Now.Hour < 8)
                {
                    // 早8点之前：筛选前一日 20:00:00 之后的数据（跨天场景）
                    DateTime yesterday = today.AddDays(-1); // 前一天的日期
                    filterStartTime = new DateTime(yesterday.Year, yesterday.Month, yesterday.Day, 20, 0, 0);
                }

                // 3. 应用筛选条件（此时 filterStartTime 是 DateTime 类型，EF Core 可正常翻译）
                query = query.Where(c => c.start_time >= filterStartTime);

                // 后续其他筛选条件（不受影响）
                query = query.Where(c => c.code_type == request.type);

                var items = await query.ToListAsync();


                // 统计 type=cell 的数量和百分比（可选）
                int totalCount = items.Count;
                int TypeCount = items.Count(item => item.code_type == request.type && item.station_name == keyValuePairs["Process"].ToString() && item.status == 4);
                int accomplish = items.Count(item => item.status == 3);
                decimal TypePercentage = 100 - (totalCount == 0 ? 0 : Math.Round((decimal)accomplish / totalCount * 100, 2));

                return Ok(new
                {
                    code = 200,
                    output = TypeCount,
                    yieldRate = TypePercentage,
                    total = totalCount,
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
        /// 生产信息展示查询
        /// </summary>
        /// <param name="request">查询参数（支持条码、工单、时间范围和分页）</param>
        /// <returns>返回分页数据和总条数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="500">服务器异常</response>
        [HttpPost]
        public async Task<IActionResult> Exhibiting([FromBody] ManufactureRequest request)
        {
            try
            {
                //可查询多个工单
                string[] strings = request.type.Split(',');
                List<Work_order_info> values = new List<Work_order_info>(); // 明确指定类型为工单实体
                foreach (var s in strings)
                {
                    var work = await _context.work_order_info
                        .Where(c => c.work_type == s && c.status == 2)
                        .ToListAsync();

                    if (work.Any())
                    {
                        // 使用AddRange添加列表中的所有元素，而不是Add添加整个列表
                        values.AddRange(work);
                    }
                }

                return Ok(new
                {
                    code = 200,
                    Data = values, // 现在Data是单层数组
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
        /// 24小时停机时间统计
        /// </summary>
        /// <param name="request">查询参数（支持条码、工单、时间范围和分页）</param>
        /// <returns>返回分页数据和总条数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="500">服务器异常</response>
        [HttpGet]
        public async Task<IActionResult> Downtimestatistics()
        {
            try
            {
                // 获取工序列表
                var processItems = await _context.process_info.ToListAsync();

                if (!processItems.Any())
                {
                    return NotFound(new { code = 400, message = $"未找到工序在mes上的配置" });
                }

                // 先查询是否存在相同的数据
                var itemsToUpdate = await _context.equipment_status.ToListAsync();

                if (!itemsToUpdate.Any())
                {
                    return NotFound(new { code = 400, message = $"未找到相关设备状态在数据库存在" });
                }

                // 1. 提前构造筛选所需的时间（避免在 LINQ 中使用 ToString 转换）
                DateTime today = DateTime.Now.Date; // 获取当前日期（不含时分秒，如 2024-08-26 00:00:00）
                DateTime filterStartTime = DateTime.MinValue; // 初始化筛选起始时间

                // 2. 根据当前小时确定筛选起始时间
                if (DateTime.Now.Hour >= 8 && DateTime.Now.Hour < 20 && itemsToUpdate[0].down_lock == 0)
                {
                    // 执行修改操作
                    foreach (var item in itemsToUpdate)
                    {
                        item.down_time = 0;
                        item.down_lock = 1;
                    }
                    await _context.SaveChangesAsync();
                }
                else if (DateTime.Now.Hour >= 20 || DateTime.Now.Hour < 8 && itemsToUpdate[0].down_lock == 1)
                {
                    // 执行修改操作
                    foreach (var item in itemsToUpdate)
                    {
                        item.down_time = 0;
                        item.down_lock = 0;
                    }
                    await _context.SaveChangesAsync();
                }

                return Ok(new
                {
                    code = 200,
                    Data = itemsToUpdate, // 现在Data是单层数组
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
        /// 设备稼动率计算
        /// </summary>
        /// <param name="request">查询参数（支持条码、工单、时间范围和分页）</param>
        /// <returns>返回分页数据和总条数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="500">服务器异常</response>
        [HttpGet]
        public async Task<IActionResult> operatingrate()
        {
            try
            {
                // 筛选 + 无需加载全量字段（可选，进一步优化性能）
                var allTargetProcesses = await _context.process_info
                    .Where(c => c.process_type == "cell" || c.process_type == "model" || c.process_type == "pack")
                    .ToListAsync();

                var processDict = allTargetProcesses
                    .GroupBy(c => c.process_type)
                    .ToDictionary(
                        group => group.Key,
                        group => group.OrderByDescending(c => c.sort_order).FirstOrDefault() // 值：该组最大序号记录
                    );

                var processItems = processDict.TryGetValue("cell", out var cellItem) ? cellItem : null;
                var processItems2 = processDict.TryGetValue("model", out var modelItem) ? modelItem : null;
                var processItems3 = processDict.TryGetValue("pack", out var packItem) ? packItem : null;

                // 1. 构造当天的时间范围（00:00:00 至 23:59:59.999）
                DateTime today = DateTime.Now.Date; // 当天 00:00:00
                DateTime tomorrow = today.AddDays(1); // 次日 00:00:00（作为结束边界）

                // 2. 单次查询所有符合条件的数据
                // 条件：status=4 + end_time 在当天 + code_type 为 cell/model/pack
                var allCompleteddata = await _context.birthProcessInfo
                    .Where(c => c.status == 4
                             && c.end_time >= today // 大于等于当天 00:00:00
                             && c.end_time < tomorrow // 小于次日 00:00:00（即当天 23:59:59.999 前）
                             && new[] { "cell", "model", "pack" }.Contains(c.code_type))
                    .ToListAsync();


                var targetWorkTypes = new[] { "cell", "model", "pack" };

                var work = await _context.work_order_info
                    .Where(c => c.status == 2
                             && targetWorkTypes.Contains(c.work_type)).ToListAsync();

                // 3. （可选）内存中拆分三种类型的数据，便于前端使用
                var cellWork = work.Where(c => c.work_type == "cell").ToList();
                var modelWork = work.Where(c => c.work_type == "model").ToList();
                var packWork = work.Where(c => c.work_type == "pack").ToList();

                var hourlyDataList = new List<object>();
                for (int hour = 0; hour < 24; hour++)
                {

                    // 1. 定义当前小时段的精准时间范围（如 08:00:00 至 08:59:59.999）
                    DateTime hourStart = today.AddHours(hour);       // 时段开始时间
                    DateTime hourEnd = hourStart.AddHours(1);        // 时段结束时间（下一小时）

                    // 2. 筛选当前时段内的所有数据
                    var dataInCurrentHour = allCompleteddata
                        .Where(c => c.end_time >= hourStart && c.end_time < hourEnd)
                        .ToList();

                    // 3. 统计当前时段内各类型数据量
                    int cellCount = dataInCurrentHour.Count(c => c.code_type == "cell");
                    int modelCount = dataInCurrentHour.Count(c => c.code_type == "model");
                    int packCount = dataInCurrentHour.Count(c => c.code_type == "pack");

                    //长度0的话会报错所以这样写
                    int cellnumber = cellWork.Count==0? 0: cellWork[0].birth_number;
                    int modelnumber = modelWork.Count == 0 ? 0 : modelWork[0].birth_number;
                    int packnumber = packWork.Count == 0 ? 0 : packWork[0].birth_number;

                    double cellactivation = (Convert.ToDouble(cellCount) / Convert.ToDouble(cellnumber)) * 100;
                    double modelactivation = (Convert.ToDouble(modelCount) / Convert.ToDouble(modelnumber)) * 100;
                    double packactivation = (Convert.ToDouble(packCount) / Convert.ToDouble(packnumber)) * 100;
                    hourlyDataList.Add(new { name = $"{hourStart.Hour:00}", cellvalue = cellactivation, modelvalue = modelactivation, packvalue = packactivation });
                }


                return Ok(new
                {
                    code = 200,
                    Data = hourlyDataList, // 现在Data是单层数组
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
        /// 设备状态（康晋）
        /// </summary>
        /// <param name="request">查询参数（支持条码、工单、时间范围和分页）</param>
        /// <returns>返回分页数据和总条数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="500">服务器异常</response>
        [HttpGet]
        public async Task<IActionResult> EquipmentStatusKJ()
        {
            try
            {

                // 先查询是否存在相同的数据
                var itemsToUpdate = await _context.equipment_status.ToListAsync();

                if (!itemsToUpdate.Any())
                {
                    return NotFound(new { code = 400, message = $"未找到相关设备状态在数据库存在" });
                }

                return Ok(new
                {
                    code = 200,
                    Data = itemsToUpdate, // 现在Data是单层数组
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
        /// 生产良率（当班）
        /// </summary>
        /// <param name="request">查询参数（支持条码、工单、时间范围和分页）</param>
        /// <returns>返回分页数据和总条数</returns>
        /// <response code="200">查询成功</response>
        /// <response code="500">服务器异常</response>
        [HttpGet]
        public async Task<IActionResult> Shiftyieldrate()
        {
            try
            {
                // 获取工序列表
                var processItems = await _context.process_info.ToListAsync();

                if (!processItems.Any())
                {
                    return NotFound(new { code = 404, message = $"工序表未创建数据" });
                }

                // 1. 提前构造筛选所需的时间（避免在 LINQ 中使用 ToString 转换）
                DateTime today = DateTime.Now.Date; // 获取当前日期（不含时分秒，如 2024-08-26 00:00:00）
                DateTime filterStartTime = DateTime.MinValue; // 初始化筛选起始时间

                // 2. 根据当前小时确定筛选起始时间
                if (DateTime.Now.Hour >= 8 && DateTime.Now.Hour < 20)
                {
                    // 早8点-晚8点：筛选当日 08:00:00 之后的数据
                    filterStartTime = new DateTime(today.Year, today.Month, today.Day, 8, 0, 0);
                }
                else if (DateTime.Now.Hour >= 20)
                {
                    // 晚8点及之后：筛选当日 20:00:00 之后的数据
                    filterStartTime = new DateTime(today.Year, today.Month, today.Day, 20, 0, 0);
                }
                else if (DateTime.Now.Hour < 8)
                {
                    // 早8点之前：筛选前一日 20:00:00 之后的数据（跨天场景）
                    DateTime yesterday = today.AddDays(-1); // 前一天的日期
                    filterStartTime = new DateTime(yesterday.Year, yesterday.Month, yesterday.Day, 20, 0, 0);
                }

                // 直接使用实体类的属性
                var cellquery = _context.cell_data.AsQueryable();
                cellquery = cellquery.Where(c => c.end_time >= filterStartTime);
                var cellitems = await cellquery.ToListAsync();

                // 直接使用实体类的属性
                var modelquery = _context.module_data.AsQueryable();
                modelquery = modelquery.Where(c => c.end_time >= filterStartTime);
                var modelitems = await modelquery.ToListAsync();

                // 直接使用实体类的属性
                var packquery = _context.pack_data.AsQueryable();
                packquery = packquery.Where(c => c.end_time >= filterStartTime);
                var packitems = await packquery.ToListAsync();
                List<object> itemsdata = new List<object>();
                foreach (var item in processItems)
                {
                    if (item.process_type == "cell")
                    {
                        var cellcountdata = cellitems.Where(c => c.station_code == item.wk_cd);
                        if (cellcountdata.Any())
                        {
                            var celldataOK = cellcountdata.Where(c => c.process_status == 1);
                            var celldataNG = cellcountdata.Where(c => c.process_status == 2);

                            //电芯良率计算 (保留2位小数，看板展示标准格式)
                            int okCount = celldataOK.Count();
                            int ngCount = celldataNG.Count();
                            decimal cellYieldRate = (decimal)okCount / (okCount + ngCount) * 100;
                            // 保留2位小数（必加，看板显示 99.50% 而不是 99.5000001%）
                            cellYieldRate = Math.Round(cellYieldRate, 2);
                            itemsdata.Add(new { name = item.wk_nm, value = cellYieldRate });
                        }
                        else
                        {
                            itemsdata.Add(new { name = item.wk_nm, value = 0 });
                        }
                    }
                    else if (item.process_type == "model")
                    {
                        var modelcountdata = modelitems.Where(c => c.station_code == item.wk_cd);
                        if (modelcountdata.Any())
                        {
                            var modeldataOK = modelcountdata.Where(c => c.process_status == 1);
                            var modeldataNG = modelcountdata.Where(c => c.process_status == 2);

                            //电芯良率计算 (保留2位小数，看板展示标准格式)
                            int okCount = modeldataOK.Count();
                            int ngCount = modeldataNG.Count();
                            decimal modelYieldRate = (decimal)okCount / (okCount + ngCount) * 100;
                            // 保留2位小数（必加，看板显示 99.50% 而不是 99.5000001%）
                            modelYieldRate = Math.Round(modelYieldRate, 2);
                            itemsdata.Add(new { name = item.wk_nm, value = modelYieldRate });
                        }
                        else
                        {
                            itemsdata.Add(new { name = item.wk_nm, value = 0 });
                        }
                    }
                    else if (item.process_type == "pack")
                    {
                        var packcountdata = packitems.Where(c => c.station_code == item.wk_cd);
                        if (packcountdata.Any())
                        {
                            var packdataOK = packcountdata.Where(c => c.process_status == 1);
                            var packdataNG = packcountdata.Where(c => c.process_status == 2);

                            //电芯良率计算 (保留2位小数，看板展示标准格式)
                            int okCount = packdataOK.Count();
                            int ngCount = packdataNG.Count();
                            decimal packYieldRate = (decimal)okCount / (okCount + ngCount) * 100;
                            // 保留2位小数（必加，看板显示 99.50% 而不是 99.5000001%）
                            packYieldRate = Math.Round(packYieldRate, 2);
                            itemsdata.Add(new { name = item.wk_nm, value = packYieldRate });
                        }
                        else
                        {
                            itemsdata.Add(new { name = item.wk_nm, value = 0 });
                        }
                    }
                }

                return Ok(new
                {
                    code = 200,
                    data = itemsdata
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
