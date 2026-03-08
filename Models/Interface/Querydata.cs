namespace WebApplication1.Models
{
    // 查询数据模型
    public class Querydata
    {
        public string code { get; set; }
        public string work_order { get; set; }
        public string product_code { get; set; }
        public int? status { get; set; }
        public DateTime? start_time { get; set; }
        public DateTime? end_time { get; set; }
    }
}
