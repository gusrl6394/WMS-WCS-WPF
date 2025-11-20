using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace Web.Utils
{
    public static class JsonExtensions
    {
        // .NET 9 최적화: 옵션 인스턴스를 static으로 만들어 재사용 (메모리 절약 + 속도 향상)
        private static readonly JsonSerializerOptions _writeOptions = new()
        {
            // 1. 한글 깨짐 방지 (가장 중요)
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
            // 또는 내부 시스템용이라면 아래처럼 더 과감하게 풀어도 됩니다.
            // Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,

            // 2. 줄바꿈 없이 저장 (DB 용량 절약)
            WriteIndented = false,

            // 3. (선택) 카멜케이스 자동 변환 (MyProp -> myProp)
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        /// <summary>
        /// 어떤 객체든 DB 저장용 JSON 문자열로 변환합니다.
        /// </summary>
        public static string? ToJson(this object? obj)
        {
            if (obj == null) return null;
            return JsonSerializer.Serialize(obj, _writeOptions);
        }
    }
}
