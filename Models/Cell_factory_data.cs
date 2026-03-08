using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Cell_factory_data
    {
        [Key] // 设置为主键
        public long id { get; set; }
        public string code { get; set; }
        public string gears { get; set; }
        public string capacity { get; set; }
        public string voltage { get; set; }
        public string resistance { get; set; }
        public DateTime? test_time { get; set; }
        public string manufacturers { get; set; }
    }
}