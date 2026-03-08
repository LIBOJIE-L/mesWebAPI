using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Loginfo
    {
        [Key] // 设置为主键
        public long id { get; set; }
        public string IP { get; set; }
        public string Interface_name { get; set; }
        public string Request { get; set; }
        public string response { get; set; }
        public DateTime create_time { get; set; }
        public string endtime { get; set; }

    }
}