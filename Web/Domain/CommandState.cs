namespace Web.Domain
{
    public enum CommandState
    {
        Pending = 0,   // 대기중
        Sent = 1,      // 전송됨 (PLC/장비로 보냄)
        Acked = 2,     // 장비가 받았다고 응답함 (성공 처리)
        Failed = 9     // 실패
    }
}
