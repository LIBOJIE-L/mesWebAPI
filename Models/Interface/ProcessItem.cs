namespace WebApplication1.Models.Interface
{
    // 查询产品详情进度模型结构
    public class ProcessItem
    {
        public string station_name { get; set; }
        public string station_code { get; set; }
        public DateTime? start_time { get; set; }
        public DateTime? end_time { get; set; }
        public long? process_status { get; set; }
        public int? is_repair { get; set; }
        public string process_data { get; set; }
    }

    /// <summary>
    /// 过站数据模型结构
    /// </summary>
    public class StopoverItem
    {
        public string id { get; set; }
        public string selecting_processes { get; set; }
        public DateTime? type { get; set; }
        public DateTime? parameter_name { get; set; }
        public long? parameter_code { get; set; }
        public int? parameter_upper { get; set; }
        public string parameter_lower { get; set; }
    }
}
