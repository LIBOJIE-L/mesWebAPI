using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Individual_materials
    {
        [Key] // 设置为主键
        public long id { get; set; }
        public string materialSn { get; set; }
        public string SNcode { get; set; }
        public string materialName { get; set; }
        public string materialCode { get; set; }
        public DateTime? create_time { get; set; }
        public string deviceCode { get; set; }
        public string type { get; set; }

    }
}