using Newtonsoft.Json.Linq;
using System.ComponentModel.DataAnnotations;
using WebApplication1.Models.新文件夹;

namespace WebApplication1.Models.Input_parameter_structure
{
    /// <summary>
    /// 电芯进度查询参数
    /// </summary>
    public class ProgressCheckRequest
    {
        /// <summary>
        /// 电芯编码（必填）
        /// </summary>
        [Required(ErrorMessage = "code 不能为空")]
        public string? Code { get; set; }

        /// <summary>
        /// 类型（必填，1-电芯/2-模组/3-Pack）
        /// </summary>
        [Required(ErrorMessage = "type 不能为空")]
        public string? Type { get; set; }
    }

    /// <summary>
    /// 数据查询参数（分页）
    /// </summary>
    public class DataViewRequest
    {
        /// <summary>
        /// 条码（可选，精确匹配）
        /// </summary>
        public string? Code { get; set; }

        /// <summary>
        /// 工单（可选，精确匹配）
        /// </summary>
        public string? Work { get; set; }

        /// <summary>
        /// 开始时间（可选，格式：yyyy-MM-dd HH:mm:ss）
        /// </summary>
        public string? StartDate { get; set; }

        /// <summary>
        /// 结束时间（可选，格式：yyyy-MM-dd HH:mm:ss）
        /// </summary>
        public string? EndDate { get; set; }

        /// <summary>
        /// 每页条数（可选，默认50）
        /// </summary>
        public int CurrentChange { get; set; } = 50;

        /// <summary>
        /// 当前页码（可选，默认1）
        /// </summary>
        public int CurrentPage { get; set; } = 1;

        /// <summary>
        /// 类型，Cell电芯。Module模组。Pack电池包
        /// </summary>
        public string? Type { get; set; } = "Cell";
    }

    /// <summary>
    /// 数据查询参数（分页）
    /// </summary>
    public class FactorydataViewRequest
    {
        /// <summary>
        /// 条码（可选，精确匹配）
        /// </summary>
        public string? Code { get; set; }

        /// <summary>
        /// 档位
        /// </summary>
        public string? gears { get; set; }

        /// <summary>
        /// 每页条数
        /// </summary>
        public int CurrentChange { get; set; }

        /// <summary>
        /// 当前页码
        /// </summary>
        public int CurrentPage { get; set; }

        /// <summary>
        /// 容量
        /// </summary>
        public string? capacity { get; set; }

        /// <summary>
        /// 电压
        /// </summary>
        public string? voltage { get; set; }

        /// <summary>
        /// 内阻
        /// </summary>
        public string? resistance { get; set; }


        /// <summary>
        /// 开始时间（可选，格式：yyyy-MM-dd HH:mm:ss）
        /// </summary>
        public string? StartDate { get; set; }

        /// <summary>
        /// 结束时间（可选，格式：yyyy-MM-dd HH:mm:ss）
        /// </summary>
        public string? EndDate { get; set; }

        /// <summary>
        /// 厂家
        /// </summary>
        public string? manufacturers { get; set; }
    }

    /// <summary>
    /// 数据查询参数（分页）
    /// </summary>
    public class StopoverDataViewRequest
    {
        /// <summary>
        /// 条码（可选，精确匹配）
        /// </summary>
        public string? Code { get; set; }

        /// <summary>
        /// 设备编号（可选，精确匹配）
        /// </summary>
        public string? Devicecode { get; set; }

        /// <summary>
        /// 每页条数
        /// </summary>
        public int CurrentChange { get; set; }

        /// <summary>
        /// 当前页码
        /// </summary>
        public int CurrentPage { get; set; }

        /// <summary>
        /// 是否返修
        /// </summary>
        public string? repair { get; set; }

        /// <summary>
        /// 结果
        /// </summary>
        public string? result { get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        public string? Type { get; set; }

        /// <summary>
        /// 开始时间（可选，格式：yyyy-MM-dd HH:mm:ss）
        /// </summary>
        public string? StartDate { get; set; }

        /// <summary>
        /// 结束时间（可选，格式：yyyy-MM-dd HH:mm:ss）
        /// </summary>
        public string? EndDate { get; set; }
    }

    /// <summary>
    /// 数据查询参数（分页）
    /// </summary>
    public class MaterialbindingRequest
    {
        /// <summary>
        /// 物料条码（可选，精确匹配）
        /// </summary>
        public string? materialSn { get; set; }

        /// <summary>
        /// 产品条码（可选，精确匹配）
        /// </summary>
        public string? SNcode { get; set; }

        /// <summary>
        /// 每页条数
        /// </summary>
        public int CurrentChange { get; set; }

        /// <summary>
        /// 当前页码
        /// </summary>
        public int CurrentPage { get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        public string? Type { get; set; }

        /// <summary>
        /// 开始时间（可选，格式：yyyy-MM-dd HH:mm:ss）
        /// </summary>
        public string? StartDate { get; set; }

        /// <summary>
        /// 结束时间（可选，格式：yyyy-MM-dd HH:mm:ss）
        /// </summary>
        public string? EndDate { get; set; }
    }
    /// <summary>
    /// 登录请求参数
    /// </summary>
    public class Loginst
    {
        /// <summary>
        /// 用户名（必填）
        /// </summary>
        [Required(ErrorMessage = "Username不能为空")]
        public string? Username { get; set; }

        /// <summary>
        /// 密码（必填）
        /// </summary>
        [Required(ErrorMessage = "Password不能为空")]
        public string? Password { get; set; }
    }

    /// <summary>
    /// 工序表写入
    /// </summary>
    public class ProcesswriteRequest
    {
        /// <summary>
        /// 序号
        /// </summary>
        public long? id { get; set; }

        /// <summary>
        /// 工单编号（必填）
        /// </summary>
        [Required(ErrorMessage = "processcode 不能为空")]
        public string? processcode { get; set; }

        /// <summary>
        /// 工单名称（必填）
        /// </summary>
        [Required(ErrorMessage = "processname 不能为空")]
        public string? processname { get; set; }

        /// <summary>
        /// 类型（必填，cell-电芯/model-模组/pack-Pack）
        /// </summary>
        [Required(ErrorMessage = "type 不能为空")]
        public string? type { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        [Required(ErrorMessage = "creator 不能为空")]
        public string? creator { get; set; }

        /// <summary>
        /// 操作类型（1、写入 2、修改 3、删除）
        /// </summary>
        [Required(ErrorMessage = "operationtype 不能为空")]
        public string? operationtype { get; set; }

        /// <summary>
        /// 对象集合
        /// </summary>
        public List<string>? deletelist { get; set; }
    }

    /// <summary>
    /// 表读取
    /// </summary>
    public class TablegetRequest
    {
        /// <summary>
        /// 当前页（必填）
        /// </summary>
        [Required(ErrorMessage = "processcode 不能为空")]
        public int currentPage { get; set; }

        /// <summary>
        /// 当前页数量（必填）
        /// </summary>
        [Required(ErrorMessage = "processname 不能为空")]
        public int currentchange { get; set; }

    }

    /// <summary>
    /// 报警表读取
    /// </summary>
    public class EqalarmTablegetRequest
    {

        /// <summary>
        /// 设备编号
        /// </summary>
        public string? device_number { get; set; }

        /// <summary>
        /// 开始时间（可选，格式：yyyy-MM-dd HH:mm:ss）
        /// </summary>
        public string? StartDate { get; set; }

        /// <summary>
        /// 结束时间（可选，格式：yyyy-MM-dd HH:mm:ss）
        /// </summary>
        public string? EndDate { get; set; }

        /// <summary>
        /// 每页条数（可选，默认50）
        /// </summary>
        public int CurrentChange { get; set; } = 50;

        /// <summary>
        /// 当前页码（可选，默认1）
        /// </summary>
        public int CurrentPage { get; set; } = 1;

    }

    /// <summary>
    /// 菜单列表
    /// </summary>
    public class menulistRequest
    {
        /// <summary>
        /// 读取类型cell电芯。model模组，pack电池包,除了工序表，其他的不传也可以
        /// </summary>
        public string? gettype { get; set; }

        /// <summary>
        /// 类型（个体individual 批次batch）
        /// </summary>
        public string? materialtype { get; set; }
    }

    /// <summary>
    /// 写入工艺流程
    /// </summary>
    public class WriteflowRequest
    {
        /// <summary>
        /// 序号
        /// </summary>
        public long? id { get; set; }

        /// <summary>
        /// 流程编号
        /// </summary>
        public string? flow_code { get; set; }

        /// <summary>
        /// 流程名称
        /// </summary>
        public string? flow_name { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string? admin_id { get; set; }

        /// <summary>
        /// 流程数据
        /// </summary>
        public string? flowdata { get; set; }

        /// <summary>
        /// 操作类型（1、写入，2、删除）
        /// </summary>
        [Required(ErrorMessage = "type 不能为空")]
        public string? type { get; set; }

        /// <summary>
        /// 对象集合
        /// </summary>
        [Required(ErrorMessage = "deletelist 不能为空")]
        public List<string>? deletelist { get; set; }

    }

    /// <summary>
    /// 写入规则
    /// </summary>
    public class WriteruleRequest
    {
        /// <summary>
        /// 名称
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// 规则
        /// </summary>
        public string? rule { get; set; }

        /// <summary>
        /// 操作类型（1、写入，2、删除）
        /// </summary>
        [Required(ErrorMessage = "type 不能为空")]
        public string? type { get; set; }

        /// <summary>
        /// 对象集合
        /// </summary>
        [Required(ErrorMessage = "deletelist 不能为空")]
        public List<string>? deletelist { get; set; }

    }

    /// <summary>
    /// 参数值修改
    /// </summary>
    public class WriteValue_modificationRequest
    {
        /// <summary>
        /// 序号
        /// </summary>
        public long? id { get; set; }

        /// <summary>
        /// 值
        /// </summary>
        public string? Value { get; set; }

    }

    /// <summary>
    /// 配方写入
    /// </summary>
    public class WriterecipeRequest
    {
        /// <summary>
        /// 序号
        /// </summary>
        public long? id { get; set; }

        /// <summary>
        /// 配方编号
        /// </summary>
        public string? formula_number { get; set; }

        /// <summary>
        /// 配方名称
        /// </summary>
        public string? formula_name { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string? admin_id { get; set; }

        /// <summary>
        /// 配方数据
        /// </summary>
        public string? formula_data { get; set; }

        /// <summary>
        /// 物料数据
        /// </summary>
        public string? material_data { get; set; }

        /// <summary>
        /// 操作类型（1、写入，2、删除）
        /// </summary>
        [Required(ErrorMessage = "type 不能为空")]
        public string? type { get; set; }

        /// <summary>
        /// 对象集合
        /// </summary>
        [Required(ErrorMessage = "deletelist 不能为空")]
        public List<string>? deletelist { get; set; }

    }

    /// <summary>
    /// 首件配置写入
    /// </summary>
    public class WritefirstpieceRequest
    {
        /// <summary>
        /// 序号
        /// </summary>
        public long? id { get; set; }

        /// <summary>
        /// 配方编号
        /// </summary>
        public string? formula_number { get; set; }

        /// <summary>
        /// 配方名称
        /// </summary>
        public string? formula_name { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string? admin_id { get; set; }

        /// <summary>
        /// 配方数据
        /// </summary>
        public string? formula_data { get; set; }

        /// <summary>
        /// 物料数据
        /// </summary>
        public string? material_data { get; set; }

        /// <summary>
        /// 手动填写数据
        /// </summary>
        public string? manual_data { get; set; }

        /// <summary>
        /// 操作类型（1、写入，2、删除）
        /// </summary>
        [Required(ErrorMessage = "type 不能为空")]
        public string? type { get; set; }

        /// <summary>
        /// 对象集合
        /// </summary>
        [Required(ErrorMessage = "deletelist 不能为空")]
        public List<string>? deletelist { get; set; }

    }

    /// <summary>
    /// 电芯出厂数据写入
    /// </summary>
    public class WriteFactorydataRequest
    {
        /// <summary>
        /// 序号
        /// </summary>
        public long? id { get; set; }

        /// <summary>
        /// 对象集合
        /// </summary>
        [Required(ErrorMessage = "datalist 不能为空")]
        public List<factorydata_Model> datalist { get; set; }

    }

    /// <summary>
    /// 工单写入
    /// </summary>
    public class WriteworkRequest
    {
        /// <summary>
        /// 序号
        /// </summary>
        public long? id { get; set; }

        /// <summary>
        /// 工单创建人
        /// </summary>
        public string? admin_id { get; set; }

        /// <summary>
        /// 工单类型
        /// </summary>
        public string? work_type { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public string? start_time { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        public string? customerName { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public string? end_time { get; set; }

        /// <summary>
        /// 工单状态(1 未开始，2 进行中，3 已完成)
        /// </summary>
        public int? status { get; set; }

        /// <summary>
        /// 工单说明
        /// </summary>
        public string? order_details { get; set; }

        /// <summary>
        /// 工单号
        /// </summary>
        public string? order_code { get; set; }

        /// <summary>
        /// 工单名称
        /// </summary>
        public string? order_name { get; set; }

        /// <summary>
        /// 工艺路线
        /// </summary>
        public string? process_route { get; set; }

        /// <summary>
        /// 生产数量
        /// </summary>
        public int birth_number { get; set; }

        /// <summary>
        /// 配方
        /// </summary>
        public string? recipe { get; set; }

        /// <summary>
        /// 产品名称
        /// </summary>
        public string? productName { get; set; }

        /// <summary>
        /// 产品型号
        /// </summary>
        public string? productCode { get; set; }

        /// <summary>
        /// 首件配方
        /// </summary>
        public string? firstrecipe { get; set; }

        /// <summary>
        /// 操作类型（1、写入，2、删除）
        /// </summary>
        [Required(ErrorMessage = "type 不能为空")]
        public string? type { get; set; }

        /// <summary>
        /// 对象集合
        /// </summary>
        [Required(ErrorMessage = "deletelist 不能为空")]
        public List<string>? deletelist { get; set; }

    }

    /// <summary>
    /// bom写入
    /// </summary>
    public class WritebomRequest
    {

        /// <summary>
        /// 序号
        /// </summary>
        public long? id { get; set; }

        /// <summary>
        /// 物料编码
        /// </summary>
        public string? materialCode { get; set; }

        /// <summary>
        /// 物料名称
        /// </summary>
        public string? materialName { get; set; }

        /// <summary>
        /// 规则
        /// </summary>
        public string? rule { get; set; }

        /// <summary>
        /// 单位
        /// </summary>
        public string? Uint { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int? number { get; set; }
        
        /// <summary>
        /// 顺序
        /// </summary>
        public string? materialtype { get; set; }

        /// <summary>
        /// 操作类型（1、写入，2、删除）
        /// </summary>
        [Required(ErrorMessage = "type 不能为空")]
        public string? type { get; set; }

        /// <summary>
        /// 对象集合
        /// </summary>
        [Required(ErrorMessage = "deletelist 不能为空")]
        public List<string>? deletelist { get; set; }

    }

    /// <summary>
    /// 设备报警读取
    /// </summary>
    public class AlarmRequest
    {
        /// <summary>
        /// 读取数量
        /// </summary>
        [Required(ErrorMessage = "quantity 不能为空")]
        public int quantity { get; set; }
    }

    /// <summary>
    /// 设备状态读取
    /// </summary>
    public class StatusRequest
    {
        /// <summary>
        /// 设备编号
        /// </summary>
        [Required(ErrorMessage = "deviceCode 不能为空")]
        public string deviceCode { get; set; }
    }

    /// <summary>
    /// bom写入
    /// </summary>
    public class WriteuserRequest
    {
        /// <summary>
        /// 序号
        /// </summary>
        public long? id { get; set; }

        /// <summary>
        /// 账户
        /// </summary>
        public string? user { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        public string? name { get; set; }

        /// <summary>
        /// 密码
        /// </summary>
        public string? password { get; set; }

        /// <summary>
        /// 权限
        /// </summary>
        public string? jurisdiction { get; set; }

        /// <summary>
        /// 操作类型（1、写入，2、删除）
        /// </summary>
        [Required(ErrorMessage = "type 不能为空")]
        public string? type { get; set; }

        /// <summary>
        /// 对象集合
        /// </summary>
        [Required(ErrorMessage = "deletelist 不能为空")]
        public List<string>? deletelist { get; set; }

    }

    /// <summary>
    /// 生产信息展示请求参数
    /// </summary>
    public class ManufactureRequest
    {
        /// <summary>
        /// 用户名（必填）
        /// </summary>
        [Required(ErrorMessage = "type不能为空")]
        public string? type { get; set; }

    }

    /// <summary>
    /// 物料解绑请求参数
    /// </summary>
    public class MaterialunbindingRequest
    {

        /// <summary>
        /// 物料条码（可选，精确匹配）
        /// </summary>
        public string? materialSn { get; set; }

        /// <summary>
        /// 产品条码（可选，精确匹配）
        /// </summary>
        public string? SNcode { get; set; }

    }

    /// <summary>
    /// 托盘解绑请求参数
    /// </summary>
    public class UnbindingofthetrayRequest
    {

        /// <summary>
        /// 产品条码（可选，精确匹配）
        /// </summary>
        public string? SNcode { get; set; }

        /// <summary>
        /// 托盘条码（可选，精确匹配）
        /// </summary>
        public string? traycode { get; set; }

    }

    /// <summary>
    /// 托盘绑定数据信息请求参数
    /// </summary>
    public class TraybindingRequest
    {

        /// <summary>
        /// 产品条码（可选，精确匹配）
        /// </summary>
        public string? code { get; set; }

        /// <summary>
        /// 托盘码（可选，精确匹配）
        /// </summary>
        public string? traycode { get; set; }

        /// <summary>
        /// 每页条数
        /// </summary>
        public int CurrentChange { get; set; }

        /// <summary>
        /// 当前页码
        /// </summary>
        public int CurrentPage { get; set; }

    }

    public class InterfaceLogRequest
    {
        /// <summary>
        /// IP地址（可选，精确匹配）
        /// </summary>
        public string? IP { get; set; }

        /// <summary>
        /// 接口名（可选，精确匹配）
        /// </summary>
        public string? InterfaceName { get; set; }

        /// <summary>
        /// 开始时间（可选，格式：yyyy-MM-dd HH:mm:ss）
        /// </summary>
        public string? StartDate { get; set; }

        /// <summary>
        /// 结束时间（可选，格式：yyyy-MM-dd HH:mm:ss）
        /// </summary>
        public string? EndDate { get; set; }

        /// <summary>
        /// 每页条数
        /// </summary>
        public int CurrentChange { get; set; }

        /// <summary>
        /// 当前页码
        /// </summary>
        public int CurrentPage { get; set; }

    }

    /// <summary>
    /// 产品状态设置请求参数
    /// </summary>
    public class StatusSettingsRequest
    {

        /// <summary>
        /// 产品条码
        /// </summary>
        public string? SNcode { get; set; }

        /// <summary>
        /// 状态设置
        /// </summary>
        public int? Status { get; set; }

        /// <summary>
        /// 工位名称
        /// </summary>
        public string? ProcessName { get; set; }


        /// <summary>
        /// 工位编号
        /// </summary>
        public string? ProcessCode { get; set; }
    }

    public class BarcodemanagementRequest
    {

        /// <summary>
        /// 每页条数
        /// </summary>
        public int CurrentChange { get; set; }

        /// <summary>
        /// 当前页码
        /// </summary>
        public int CurrentPage { get; set; }

    }
    /// <summary>
    /// 工序表写入
    /// </summary>
    public class BarcodewritingRequest
    {
        /// <summary>
        /// 序号
        /// </summary>
        public long? id { get; set; }

        /// <summary>
        /// 工单编号（必填）
        /// </summary>
        [Required(ErrorMessage = "codeName 不能为空")]
        public string? codeName { get; set; }

        /// <summary>
        /// 工单名称（必填）
        /// </summary>
        [Required(ErrorMessage = "processname 不能为空")]
        public string? codetype { get; set; }

        /// <summary>
        /// 类型（必填，cell-电芯/model-模组/pack-Pack）
        /// </summary>
        [Required(ErrorMessage = "code 不能为空")]
        public string? code { get; set; }

        /// <summary>
        /// 操作类型（1、写入 2、修改 3、删除）
        /// </summary>
        [Required(ErrorMessage = "operationtype 不能为空")]
        public string? operationtype { get; set; }

        /// <summary>
        /// 对象集合
        /// </summary>
        public List<string>? deletelist { get; set; }
    }

    /// <summary>
    /// 数据查询参数（分页）
    /// </summary>
    public class TraydataqueryRequest
    {
        /// <summary>
        /// 条码（可选，精确匹配）
        /// </summary>
        public string? Code { get; set; }

        /// <summary>
        /// 开始时间（可选，格式：yyyy-MM-dd HH:mm:ss）
        /// </summary>
        public string? StartDate { get; set; }

        /// <summary>
        /// 结束时间（可选，格式：yyyy-MM-dd HH:mm:ss）
        /// </summary>
        public string? EndDate { get; set; }

        /// <summary>
        /// 每页条数（可选，默认50）
        /// </summary>
        public int CurrentChange { get; set; } = 50;

        /// <summary>
        /// 当前页码（可选，默认1）
        /// </summary>
        public int CurrentPage { get; set; } = 1;

    }
}
