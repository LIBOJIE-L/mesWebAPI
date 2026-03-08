using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Equipment_alarm
    {
        [Key] // 设置为主键
        public long id { get; set; }
        public string deviceCode { get; set; }
        public string deviceName { get; set; }
        public string alarmStatus { get; set; }
        public string alarmMsg { get; set; }
        public string user { get; set; }
        public DateTime? create_time { get; set; }

    }
}