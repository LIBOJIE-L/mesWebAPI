using Newtonsoft.Json.Linq;
using System.ComponentModel.DataAnnotations;
using WebApplication1.Models.新文件夹;

namespace WebApplication1.Models.Input_parameter_structure
{
    /// <summary>
    /// 获取工单请求模型
    /// </summary>
    public class publicKeyRequest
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
    /// 登录请求参数模型
    /// </summary>
    public class LoginstRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

   /// <summary>
   /// 权限获取
   /// </summary>
    public class userInfoRequest
    {
        public string accessToken{ get; set; }
    }
}
