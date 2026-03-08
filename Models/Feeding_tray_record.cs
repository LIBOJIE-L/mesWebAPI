using System.ComponentModel.DataAnnotations;
namespace WebApplication1.Models
{
    public class Feeding_tray_record
    {
        [Key] // 设置为主键
        public long id { get; set; }
        public string? station_name { get; set; }
        public string? station_code { get; set; }
        public string? traycode { get; set; }
        public DateTime? repair_time { get; set; }
    }
}