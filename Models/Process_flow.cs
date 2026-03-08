using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Process_flow
    {
        [Key] // 设置为主键
        public long id { get; set; }
        public string flow_code { get; set; }
        public string flow_name { get; set; }
        public string admin_id { get; set; }
        public string? flowdata { get; set; }
        public DateTime? create_time { get; set; }
    }
}