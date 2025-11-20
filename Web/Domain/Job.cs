using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Web.Domain;

namespace Web.DTO
{
    [Table("jobs")]
    public class Job
    {
        // DB의 'Id'가 text 타입이므로 string으로 변경
        [Key]
        public Guid Id { get; set; }
        public string PalletId { get; set; } = string.Empty;

        public string Station { get; set; } = string.Empty;

        public JobState State { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; }

        // 'CallbackUrl'은 Not Null 체크가 해제되어 있으므로 nullable(?) 처리
        public string? CallbackUrl { get; set; }
    }
}
