using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Rule_management
    {
        [Key] // 设置为主键
        public long id { get; set; }
        public string Name { get; set; }
        public string rule { get; set; }
        public DateTime? create_time { get; set; }
    }
}