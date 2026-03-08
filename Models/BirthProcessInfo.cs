using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class BirthProcessInfo
    {
        [Key] // 设置为主键
        public long id { get; set; }
        public string code { get; set; }
        public string? code_name{ get; set; }
        public string? code_type { get; set; }
        public string? productCode { get; set; }
        public int? status { get; set; }
        public string? work_order { get; set; }
        public int? is_repair { get; set; }
        public DateTime? start_time { get; set; }
        public DateTime? end_time { get; set; }
        public string? craft_code { get; set; }
        public string? station_number { get; set; }
        public string? station_name { get; set; }
        public DateTime? repair_time { get; set; }
    }
}