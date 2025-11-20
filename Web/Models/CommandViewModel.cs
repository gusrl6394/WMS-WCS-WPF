namespace Web.Models
{
    public class CommandViewModel
    {
        public string CommandId { get; set; } = string.Empty;
        public string Device { get; set; } = string.Empty;
        public string CommandName { get; set; } = string.Empty;

        public object? Args { get; set; }

        public string State { get; set; } = string.Empty;
        public string RequestId { get; set; } = string.Empty;

        public string CreatedTime { get; set; } = string.Empty;
        public string? CompletedTime { get; set; }

        // Job 정보 (Job이 연결된 경우에만 표시)
        public string? RelatedJobInfo { get; set; }
    }
}
