using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Bom_info
    {
        [Key] // 设置为主键
        public long id { get; set; }
        public string materialName { get; set; }
        public string materialCode { get; set; }
        public int? number { get; set; }
        public string rule { get; set; }
        public DateTime? create_time { get; set; }
        public string? Uint { get; set; }
        public string? materialtype { get; set; }
        

    }
}