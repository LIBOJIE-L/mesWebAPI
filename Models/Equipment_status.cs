using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Equipment_status
    {
        [Key] // 设置为主键
        public long id { get; set; }
        public string deviceCode { get; set; }
        public string heartbeat {  get; set; }
        public string deviceName { get; set; }
        public string deviceStatus { get; set; }
        public string user { get; set; }
        public int? down_time { get; set; }
        public int? down_lock { get; set; }
        
        public DateTime create_time { get; set; }

    }
}