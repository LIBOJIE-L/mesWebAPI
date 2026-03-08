using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class First_piece
    {
        [Key] // 设置为主键
        public long id { get; set; }
        public string formula_number { get; set; }
        public string formula_name { get; set; }
        public string admin_id { get; set; }
        public string? formula_data { get; set; }

        public string? material_data { get; set; }
        public string? manual_data { get; set; }
        public DateTime? create_time { get; set; }

    }
}