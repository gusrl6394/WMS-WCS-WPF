using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using Web.Domain;
using Web.Models;
using Web.Repository;
using Web.Utils;
using Web.DTO;

namespace Web.Service
{
    public class CommandService : ICommandService
    {
        private readonly AppDbContext _context;

        public CommandService(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 명령 생성 (Args는 객체로 넘기면 알아서 JSON으로 변환됨)
        /// </summary>
        public async Task<Guid> CreateCommandAsync(
            string deviceCode,
            string commandName,
            object? args = null,  // 👈 핵심: 객체를 받음
            Guid? relatedJobId = null)
        {
            var cmd = new Command
            {
                Id = Guid.NewGuid(),
                JobId = relatedJobId,
                DeviceCode = deviceCode,
                Name = commandName,
                Args = args.ToJson(),
                RequestId = Guid.NewGuid().ToString("N"),
                State = CommandState.Pending,
                CreatedAt = DateTime.UtcNow
            };

            _context.Commands.Add(cmd);
            await _context.SaveChangesAsync();

            return cmd.Id;
        }

        /// <summary>
        /// 명령 상태 업데이트 (결과 처리)
        /// </summary>
        public async Task UpdateStateAsync(Guid commandId, CommandState newState, string? note = null)
        {
            var cmd = await _context.Commands.FindAsync(commandId);
            if (cmd == null) return;

            cmd.State = newState;
            cmd.Note = note;

            // 완료 상태(Acked, Failed)라면 완료 시간 기록
            if (newState == CommandState.Acked || newState == CommandState.Failed)
            {
                cmd.CompletedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
        }

        public async Task<List<CommandViewModel>> GetCommandListAsync(int limit = 100)
        {
            // 1. DB 조회 (최신순 100개)
            // Job 정보를 같이 가져오기 위해 Include 사용
            var entities = await _context.Commands
                                         .AsNoTracking()
                                         .Include(c => c.Job)
                                         .OrderByDescending(c => c.CreatedAt)
                                         .Take(limit)
                                         .ToListAsync();

            // 2. Entity -> ViewModel 변환 (메모리 상에서 수행)
            var viewModels = new List<CommandViewModel>();

            foreach (var e in entities)
            {
                object? parsedArgs = null;
                if (!string.IsNullOrEmpty(e.Args))
                {
                    try
                    {
                        // JSON 문자열을 익명 객체(JsonElement)로 변환
                        // 이렇게 해야 API 응답에 "Args": { "x": 1 } 처럼 예쁘게 나옵니다.
                        parsedArgs = JsonSerializer.Deserialize<object>(e.Args);
                    }
                    catch
                    {
                        parsedArgs = e.Args; // 파싱 실패 시 원본 문자열 그대로
                    }
                }

                viewModels.Add(new CommandViewModel
                {
                    CommandId = e.Id.ToString(),
                    Device = e.DeviceCode,
                    CommandName = e.Name,
                    Args = parsedArgs, // 👈 변환된 객체 할당

                    State = e.State.ToString(), // Enum -> "Pending", "Acked" 문자열로
                    RequestId = e.RequestId,

                    CreatedTime = e.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"),
                    CompletedTime = e.CompletedAt?.ToString("yyyy-MM-dd HH:mm:ss"),

                    // Job이 있으면 팔레트 정보 표시, 없으면 null
                    RelatedJobInfo = e.Job != null ? $"{e.Job.PalletId} ({e.Job.Station})" : null
                });
            }

            return viewModels;
        }
    }
}
