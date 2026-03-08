using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Work_order_info
    {
        [Key] // 设置为主键
        public long id { get; set; }
        public string admin_id { get; set; }
        public string work_type { get; set; }
        public DateTime? start_time { get; set; }
        public DateTime? create_time { get; set; }
        public string? customerName { get; set; }
        public DateTime? end_time { get; set; }
        public int? status { get; set; }
        public string? order_details { get; set; }
        public string order_code { get; set; }
        public string order_name { get; set; }
        public string process_route { get; set; }
        public int birth_number { get; set; }
        public int? reality_number { get; set; }
        public string recipe { get; set; }

        public string productName { get; set; }

        public string productCode { get; set; }

        public string? firstrecipe { get; set; }
    }
}