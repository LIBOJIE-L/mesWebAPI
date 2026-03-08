using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Barcode_management
    {
        [Key] // 设置为主键
        public long id { get; set; }
        public string code_type { get; set; }
        public string code { get; set; }
        public string codeName { get; set; }
    }
}