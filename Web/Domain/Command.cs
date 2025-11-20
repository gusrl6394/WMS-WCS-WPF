using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Web.Domain;

namespace Web.DTO
{
    [Table("commands")]
    public class Command
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid? JobId { get; set; }

        // [선택] Job 테이블과 조인하기 위한 네비게이션 프로퍼티
        [ForeignKey("JobId")]
        public Job? Job { get; set; }

        [Required]
        [MaxLength(50)]
        public string DeviceCode { get; set; } = "-";

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = "START"; // or "STOP"
        public string? Args { get; set; }

        [Required]
        [MaxLength(32)]
        public string RequestId { get; set; } = Guid.NewGuid().ToString("N");
        public CommandState State { get; set; } = CommandState.Pending;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? CompletedAt { get; set; }
        public string? Note { get; set; }
    }
}
