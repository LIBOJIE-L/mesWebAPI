using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Pallet_binding
    {
        [Key] // 设置为主键
        public long id { get; set; }
        public string code { get; set; }
        public string traycode { get; set; }
        public string deviceCode { get; set; }
        public string user { get; set; }
        public DateTime? create_time { get; set; }
    }
}