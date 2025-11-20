namespace Web.Models
{

    public class JobViewModel
    {
        public string JobId { get; set; } = string.Empty; // string으로 변경
        public string PalletInfo { get; set; } = string.Empty;
        public string StatusMsg { get; set; } = string.Empty;
        public string Date { get; set; } = string.Empty;
    }
}
