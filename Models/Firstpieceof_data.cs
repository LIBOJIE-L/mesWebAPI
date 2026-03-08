using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Firstpieceof_data
    {

        [Key] // 设置为主键
        public long? id { get; set; }
        public string? selecting_processes { get; set; }
        public string? type { get; set; }
        public string? parameter_name { get; set; }
        public string? parameter_code { get; set; }
        public float? parameter_upper { get; set; }
        public float? parameter_lower { get; set; }
        public string? unit { get; set; }
        public string? verification { get; set; }
        public string? note { get; set; }
        public string? parameter_value { get; set; }
        public string? paramResult { get; set; }
        public string? code { get; set; }
        public string? Devicecode { get; set; }
        public string? Work { get; set; }
        public int? is_repair { get; set; }
        public DateTime? create_time { get; set; }

    }
}