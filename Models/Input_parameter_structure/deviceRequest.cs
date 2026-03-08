using Newtonsoft.Json.Linq;
using System.ComponentModel.DataAnnotations;
using WebApplication1.Models.新文件夹;

namespace WebApplication1.Models.Input_parameter_structure
{

    /// <summary>
    /// 用户登录请求模型
    /// </summary>
    public class loginRequest
    {
        /// <summary>
        /// 设备编号
        /// </summary>
        [Required(ErrorMessage = "deviceCode 不能为空")]
        public string? deviceCode { get; set; }

        /// <summary>
        /// 用户
        /// </summary>
        [Required(ErrorMessage = "userName 不能为空")]
        public string? userName { get; set; }

        /// <summary>
        /// 密码
        /// </summary>
        [Required(ErrorMessage = "password 不能为空")]
        public string? password { get; set; }

        /// <summary>
        /// 时间
        /// </summary>
        [Required(ErrorMessage = "timestamp 不能为空")]
        public string? timestamp { get; set; }

    }

    /// <summary>
    /// 获取工单请求模型
    /// </summary>
    public class WorkorderRequest
    {
        /// <summary>
        /// 设备编号
        /// </summary>
        [Required(ErrorMessage = "deviceCode 不能为空")]
        public string? deviceCode { get; set; }

        /// <summary>
        /// 用户
        /// </summary>
        [Required(ErrorMessage = "user 不能为空")]
        public string? user { get; set; }

        /// <summary>
        /// 时间
        /// </summary>
        [Required(ErrorMessage = "timestamp 不能为空")]
        public string? timestamp { get; set; }

        /// <summary>
        /// 工单编号
        /// </summary>
        public string? workOrderCode { get; set; }
    }

    /// <summary>
    /// 添加产品条码请求模型
    /// </summary>
    public class addProductSnRequest
    {
        /// <summary>
        /// 设备编号
        /// </summary>
        [Required(ErrorMessage = "deviceCode 不能为空")]
        public string? deviceCode { get; set; }

        /// <summary>
        /// 用户
        /// </summary>
        [Required(ErrorMessage = "user 不能为空")]
        public string? user { get; set; }

        /// <summary>
        /// 类型（必填，1-电芯/2-模组/3-Pack）
        /// </summary>
        [Required(ErrorMessage = "timestamp 不能为空")]
        public string? timestamp { get; set; }

        /// <summary>
        /// 产品SN
        /// </summary>
        [Required(ErrorMessage = "productSn 不能为空")]
        public string? productSn { get; set; }

        /// <summary>
        /// 产品类型
        /// </summary>
        [Required(ErrorMessage = "productCode 不能为空")]
        public string? productCode { get; set; }
    }

    /// <summary>
    /// 进站请求模型
    /// </summary>
    public class inboundRequest
    {
        /// <summary>
        /// 设备编号
        /// </summary>
        [Required(ErrorMessage = "deviceCode 不能为空")]
        public string? deviceCode { get; set; }

        /// <summary>
        /// 加工模式,0：正常模式，1：返修/重做模式
        /// </summary>
        public string? processedMode { get; set; }

        /// <summary>
        /// 用户
        /// </summary>
        [Required(ErrorMessage = "user 不能为空")]
        public string? user { get; set; }

        /// <summary>
        /// 时间
        /// </summary>
        [Required(ErrorMessage = "timestamp 不能为空")]
        public string? timestamp { get; set; }

        /// <summary>
        /// 产品SN
        /// </summary>
        [Required(ErrorMessage = "productSn 不能为空")]
        public string? productSn { get; set; }

    }

    /// <summary>
    /// 出站请求模型
    /// </summary>
    public class outboundRequest
    {
        /// <summary>
        /// 设备编号
        /// </summary>
        [Required(ErrorMessage = "deviceCode 不能为空")]
        public string? deviceCode { get; set; }

        /// <summary>
        /// 加工模式,0：正常模式，1：返修/重做模式
        /// </summary>
        public string? processedMode { get; set; }

        /// <summary>
        /// 用户
        /// </summary>
        [Required(ErrorMessage = "user 不能为空")]
        public string? user { get; set; }

        /// <summary>
        /// 时间
        /// </summary>
        [Required(ErrorMessage = "timestamp 不能为空")]
        public string? timestamp { get; set; }

        /// <summary>
        /// 产品SN
        /// </summary>
        [Required(ErrorMessage = "productSn 不能为空")]
        public string? productSn { get; set; }

        /// <summary>
        /// 上传参数
        /// </summary>
        [Required(ErrorMessage = "Params 不能为空")]
        public List<outParams>? Params { get; set; }

        /// <summary>
        /// 上传物料
        /// </summary>
        [Required(ErrorMessage = "materials 不能为空")]
        public List<outMaterials>? materials { get; set; }
    }

    /// <summary>
    /// 首件出站请求模型
    /// </summary>
    public class firstoutboundRequest
    {
        /// <summary>
        /// 设备编号
        /// </summary>
        [Required(ErrorMessage = "deviceCode 不能为空")]
        public string? deviceCode { get; set; }

        /// <summary>
        /// 用户
        /// </summary>
        [Required(ErrorMessage = "user 不能为空")]
        public string? user { get; set; }

        /// <summary>
        /// 时间
        /// </summary>
        [Required(ErrorMessage = "timestamp 不能为空")]
        public string? timestamp { get; set; }

        /// <summary>
        /// 产品SN
        /// </summary>
        [Required(ErrorMessage = "productSn 不能为空")]
        public string? productSn { get; set; }

        /// <summary>
        /// 上传参数
        /// </summary>
        [Required(ErrorMessage = "Params 不能为空")]
        public List<outParams>? Params { get; set; }

        /// <summary>
        /// 上传物料
        /// </summary>
        [Required(ErrorMessage = "materials 不能为空")]
        public List<outMaterials>? materials { get; set; }
    }

    /// <summary>
    /// 校验请求模型
    /// </summary>
    public class scanCodeCheckRequest
    {
        /// <summary>
        /// 设备编号
        /// </summary>
        [Required(ErrorMessage = "deviceCode 不能为空")]
        public string? deviceCode { get; set; }

        /// <summary>
        /// 用户
        /// </summary>
        [Required(ErrorMessage = "user 不能为空")]
        public string? user { get; set; }

        /// <summary>
        /// 时间
        /// </summary>
        [Required(ErrorMessage = "timestamp 不能为空")]
        public string? timestamp { get; set; }

        /// <summary>
        /// 产品SN
        /// </summary>
        [Required(ErrorMessage = "productSn 不能为空")]
        public string? productSn { get; set; }

        /// <summary>
        /// 物料名称
        /// </summary>
        [Required(ErrorMessage = "materialName 不能为空")]
        public string? materialName { get; set; }


        /// <summary>
        /// 物料类型（individual个体，batch批次，product产品）
        /// </summary>
        public string? materialtype { get; set; }
    }

    /// <summary>
    /// 设备报警请求模型
    /// </summary>
    public class deviceAlarmRequest
    {
        /// <summary>
        /// 报警编码
        /// </summary>
        [Required(ErrorMessage = "alarmCode 不能为空")]
        public string? alarmCode { get; set; }

        /// <summary>
        /// 报警信息
        /// </summary>
        [Required(ErrorMessage = "alarmMsg 不能为空")]
        public string? alarmMsg { get; set; }

        /// <summary>
        /// 报警状态,0：解除报警，1：发生报警
        /// </summary>
        [Required(ErrorMessage = "alarmStatus 不能为空")]
        public string? alarmStatus { get; set; }

        /// <summary>
        /// 设备编号
        /// </summary>
        [Required(ErrorMessage = "deviceCode 不能为空")]
        public string? deviceCode { get; set; }

        /// <summary>
        /// 用户
        /// </summary>
        [Required(ErrorMessage = "user 不能为空")]
        public string? user { get; set; }

        /// <summary>
        /// 时间
        /// </summary>
        [Required(ErrorMessage = "timestamp 不能为空")]
        public string? timestamp { get; set; }
    }

    /// <summary>
    /// 托盘请求模型
    /// </summary>
    public class PalletsetRequest
    {
        /// <summary>
        /// 产品条码
        /// </summary>
        [Required(ErrorMessage = "productSn 不能为空")]
        public string? productSn { get; set; }

        /// <summary>
        /// 托盘码
        /// </summary>
        [Required(ErrorMessage = "trayCode 不能为空")]
        public string? trayCode { get; set; }

        /// <summary>
        /// 状态,0：解绑，1：绑定
        /// </summary>
        [Required(ErrorMessage = "status 不能为空")]
        public string? status { get; set; }

        /// <summary>
        /// 设备编号
        /// </summary>
        [Required(ErrorMessage = "deviceCode 不能为空")]
        public string? deviceCode { get; set; }

        /// <summary>
        /// 用户
        /// </summary>
        [Required(ErrorMessage = "user 不能为空")]
        public string? user { get; set; }

        /// <summary>
        /// 时间
        /// </summary>
        [Required(ErrorMessage = "timestamp 不能为空")]
        public string? timestamp { get; set; }
    }

    /// <summary>
    /// 托盘请求模型
    /// </summary>
    public class Cell_factory_dataRequest
    {
        /// <summary>
        /// 产品条码
        /// </summary>
        [Required(ErrorMessage = "productSn 不能为空")]
        public string? productSn { get; set; }

        /// <summary>
        /// 设备编号
        /// </summary>
        [Required(ErrorMessage = "deviceCode 不能为空")]
        public string? deviceCode { get; set; }

        /// <summary>
        /// 用户
        /// </summary>
        [Required(ErrorMessage = "user 不能为空")]
        public string? user { get; set; }

        /// <summary>
        /// 时间
        /// </summary>
        [Required(ErrorMessage = "timestamp 不能为空")]
        public string? timestamp { get; set; }
    }

    /// <summary>
    /// 托盘请求模型
    /// </summary>
    public class GetproductRequest
    {

        /// <summary>
        /// 托盘码
        /// </summary>
        [Required(ErrorMessage = "trayCode 不能为空")]
        public string trayCode { get; set; }

        /// <summary>
        /// 设备编号
        /// </summary>
        [Required(ErrorMessage = "deviceCode 不能为空")]
        public string deviceCode { get; set; }

        /// <summary>
        /// 用户
        /// </summary>
        [Required(ErrorMessage = "user 不能为空")]
        public string user { get; set; }

        /// <summary>
        /// 时间
        /// </summary>
        [Required(ErrorMessage = "timestamp 不能为空")]
        public string timestamp { get; set; }
    }

    /// <summary>
    /// 设备状态请求模型
    /// </summary>
    public class deviceStatusRequest
    {
        /// <summary>
        /// 设备编号
        /// </summary>
        [Required(ErrorMessage = "deviceCode 不能为空")]
        public string? deviceCode { get; set; }

        /// <summary>
        /// 设备状态,1:自动状态 2:手动状态3:待机状态 4:故障状态 5:维护状态 6:停机状态
        /// </summary>
        [Required(ErrorMessage = "deviceStatus 不能为空")]
        public string? deviceStatus { get; set; }

        /// <summary>
        /// 用户
        /// </summary>
        [Required(ErrorMessage = "user 不能为空")]
        public string? user { get; set; }

        /// <summary>
        /// 时间
        /// </summary>
        [Required(ErrorMessage = "timestamp 不能为空")]
        public string? timestamp { get; set; }

      

    }

    /// <summary>
    /// 设备状态请求模型
    /// </summary>
    public class deviceHeartBeatRequest
    {
        /// <summary>
        /// 设备编号
        /// </summary>
        [Required(ErrorMessage = "deviceCode 不能为空")]
        public string? deviceCode { get; set; }

        /// <summary>
        /// 在线状态,0：离线，1：在线
        /// </summary>
        [Required(ErrorMessage = "deviceStatus 不能为空")]
        public string? isOnline { get; set; }

        /// <summary>
        /// 用户
        /// </summary>
        [Required(ErrorMessage = "user 不能为空")]
        public string? user { get; set; }

        /// <summary>
        /// 时间
        /// </summary>
        [Required(ErrorMessage = "timestamp 不能为空")]
        public string? timestamp { get; set; }



    }

    /// <summary>
    /// 获取服务器时间请求模型
    /// </summary>
    public class getServerDateTimeRequest
    {
        /// <summary>
        /// 设备编号
        /// </summary>
        [Required(ErrorMessage = "deviceCode 不能为空")]
        public string? deviceCode { get; set; }

        /// <summary>
        /// 用户
        /// </summary>
        [Required(ErrorMessage = "user 不能为空")]
        public string? user { get; set; }

        /// <summary>
        /// 时间
        /// </summary>
        [Required(ErrorMessage = "timestamp 不能为空")]
        public string? timestamp { get; set; }

    }

    /// <summary>
    /// 获取产品唯一编码请求模型
    /// </summary>
    public class getProductSnRequest
    {
        /// <summary>
        /// 设备编号
        /// </summary>
        [Required(ErrorMessage = "deviceCode 不能为空")]
        public string? deviceCode { get; set; }

        /// <summary>
        /// 条码类型
        /// </summary>
        public string? bartype { get; set; }

        /// <summary>
        /// 用户
        /// </summary>
        [Required(ErrorMessage = "user 不能为空")]
        public string? user { get; set; }

        /// <summary>
        /// 类型（必填，1-电芯/2-模组/3-Pack）
        /// </summary>
        [Required(ErrorMessage = "timestamp 不能为空")]
        public string? timestamp { get; set; }
    }

    /// <summary>
    /// 上料托盘记录请求模型
    /// </summary>
    public class feedingtrayRequest
    {
        /// <summary>
        /// 设备编号
        /// </summary>
        [Required(ErrorMessage = "deviceCode 不能为空")]
        public string? deviceCode { get; set; }

        /// <summary>
        /// 托盘编码
        /// </summary>
        [Required(ErrorMessage = "traycode 不能为空")]
        public string? traycode { get; set; }

        /// <summary>
        /// 时间
        /// </summary>
        [Required(ErrorMessage = "timestamp 不能为空")]
        public string? timestamp { get; set; }

    }

    /// <summary>
    /// 电芯码获取模组码模型
    /// </summary>
    public class cellgetproductRequest
    {
        /// <summary>
        /// 设备编号
        /// </summary>
        [Required(ErrorMessage = "deviceCode 不能为空")]
        public string? deviceCode { get; set; }

        /// <summary>
        /// 用户
        /// </summary>
        [Required(ErrorMessage = "user 不能为空")]
        public string? user { get; set; }

        /// <summary>
        /// 时间
        /// </summary>
        [Required(ErrorMessage = "timestamp 不能为空")]
        public string? timestamp { get; set; }

        /// <summary>
        /// 产品SN
        /// </summary>
        [Required(ErrorMessage = "productSn 不能为空")]
        public string? productSn { get; set; }
    }
}
