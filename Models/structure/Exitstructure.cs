using Newtonsoft.Json.Linq;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models.新文件夹
{

    /// <summary>
    /// 出站参数模型
    /// </summary>
    public class outParams
    {
        /// <summary>
        /// 参数编码
        /// </summary>
        [Required(ErrorMessage = "paramCode 不能为空")]
        public string? paramCode { get; set; }

        /// <summary>
        /// 参数名称
        /// </summary>
        [Required(ErrorMessage = "paramName 不能为空")]
        public string? paramName { get; set; }

        /// <summary>
        /// 参数判断范围
        /// </summary>
        [Required(ErrorMessage = "paramRange 不能为空")]
        public string? paramRange { get; set; }

        /// <summary>
        /// 参数结果,1：OK，0：NG，没结果的参数默认填OK
        /// </summary>
        [Required(ErrorMessage = "paramResult 不能为空")]
        public string? paramResult { get; set; }


        /// <summary>
        /// 参数值
        /// </summary>
        [Required(ErrorMessage = "paramValue 不能为空")]
        public string? paramValue { get; set; }

        /// <summary>
        /// 参数单位，空值用 / 表示
        /// </summary>
        [Required(ErrorMessage = "paramUnit 不能为空")]
        public string? paramUnit { get; set; }

    }

    /// <summary>
    /// 出厂数据模型
    /// </summary>
    public class factorydata_Model
    {
        /// <summary>
        /// 容量
        /// </summary>
        [Required(ErrorMessage = "capacity 不能为空")]
        public string? capacity { get; set; }

        /// <summary>
        /// 电池条码
        /// </summary>
        [Required(ErrorMessage = "codeName 不能为空")]
        public string? codeName { get; set; }

        /// <summary>
        /// 档位
        /// </summary>
        [Required(ErrorMessage = "code_type 不能为空")]
        public string? code_type { get; set; }

        /// <summary>
        /// 错误消息
        /// </summary>
        public string? errorMsg { get; set; }

        /// <summary>
        /// 内阻
        /// </summary>
        [Required(ErrorMessage = "resistance 不能为空")]
        public string? resistance { get; set; }

        /// <summary>
        /// 测试时间
        /// </summary>
        [Required(ErrorMessage = "test_time 不能为空")]
        public DateTime? test_time { get; set; }

        /// <summary>
        /// 厂家
        /// </summary>
        [Required(ErrorMessage = "vendor 不能为空")]
        public string? vendor { get; set; }

        /// <summary>
        /// 电压
        /// </summary>
        [Required(ErrorMessage = "voltage 不能为空")]
        public string? voltage { get; set; }

    }

    /// <summary>
    /// 出站参数模型
    /// </summary>
    public class outMaterials
    {
        /// <summary>
        /// 物料编码
        /// </summary>
        [Required(ErrorMessage = "materialCode 不能为空")]
        public string? materialCode { get; set; }

        /// <summary>
        /// 物料名称
        /// </summary>
        [Required(ErrorMessage = "materialName 不能为空")]
        public string? materialName { get; set; }

        /// <summary>
        /// 物料序号,扫二维码得到的码
        /// </summary>
        [Required(ErrorMessage = "materialSn 不能为空")]
        public string? materialSn { get; set; }

        /// <summary>
        /// 扫码顺序
        /// </summary>
        [Required(ErrorMessage = "scanNumber 不能为空")]
        public string? scanNumber { get; set; }

    }

}
