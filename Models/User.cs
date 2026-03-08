using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class User
    {
        [Key] // 设置为主键
        public long id { get; set; }
        public string name { get; set; }
        public string user { get; set; }
        public string password { get; set; }
        public string jurisdiction { get; set; }
        public string token { get; set; }
        public DateTime? create_time { get; set; }

    }
}