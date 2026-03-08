using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace WebApplication1.Models
{
    public class Process_info
    {
        [Key] // 标记为主键
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] //添加时自动生成（自增），更新时不变化
        public long process_id { get; set; }

        public string? wk_cd { get; set; }
        public string? wk_nm { get; set; }
        public string? admin_id { get; set; }
        public DateTime? create_time { get; set; }
        public string? process_type { get; set; }

        public int sort_order { get; set; }
    }
}