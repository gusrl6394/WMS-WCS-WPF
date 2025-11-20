namespace Web.Domain
{
    public enum JobState
    {
        Scheduled = 0,  // 작업 생성 및 대기
        Dispatched = 1, // 스캐너 인식, 처리 대기
        Running = 2,    // 진행 중
        Succeeded = 3,  // 성공
        Failed = 4      // 실패
    }
}
