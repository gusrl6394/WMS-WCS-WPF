using Microsoft.EntityFrameworkCore;
using Web.Domain;
using Web.DTO;
using Web.Models;
using Web.Repository;

namespace Web.Service
{
    public class JobService : IJobService
    {
        private readonly AppDbContext _context;

        public JobService(AppDbContext context)
        {
            _context = context;
        }

        public async Task CreateJobAsync(string palletId, string station)
        {
            var newJob = new Job
            {
                // 1) GUID 생성: 여기서 유니크한 ID를 즉시 발급
                Id = Guid.NewGuid(),

                PalletId = palletId,
                Station = station,

                // 2) 초기 상태를 Enum으로 명확하게 지정
                State = JobState.Scheduled,

                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            _context.Jobs.Add(newJob);
            await _context.SaveChangesAsync();
        }

        public async Task<List<JobViewModel>> GetJobListAsync()
        {
            var entities = await _context.Jobs.AsNoTracking().OrderByDescending(j => j.CreatedAt).ToListAsync();

            return entities.Select(e => new JobViewModel
            {
                // Guid 타입을 string으로 변환하여 View에 전달
                JobId = e.Id.ToString(),

                PalletInfo = $"{e.PalletId} ({e.Station})",

                // Enum을 활용한 상태 메시지 처리 (Switch Expression)
                StatusMsg = e.State switch
                {
                    JobState.Scheduled => "대기중 (Scheduled)",
                    JobState.Dispatched => "배차됨 (Dispatched)",
                    JobState.Running => "작업중 (Running)",
                    JobState.Succeeded => "완료 (Success)",
                    JobState.Failed => "실패 (Fail)",
                    _ => "알수없음"
                },

                Date = e.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss")
            }).ToList();
        }
    }
}
