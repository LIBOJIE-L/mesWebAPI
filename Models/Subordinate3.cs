using System.ComponentModel.DataAnnotations;
namespace WebApplication1.Models
{
    public class Subordinate3
    {
        [Key] // 设置为主键
        public long id { get; set; }
        public string? station_name { get; set; }
        public string? station_code { get; set; }
        public string? process_data { get; set; }
        public int? process_status { get; set; }
        public string? work_order_id { get; set; }
        public string? code { get; set; }
        public DateTime? start_time { get; set; }
        public DateTime? end_time { get; set; }
        public int? is_repair { get; set; }
        public DateTime? repair_time { get; set; }
    }
}