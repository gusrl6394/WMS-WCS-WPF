using Microsoft.AspNetCore.Mvc;
using Web.Models;
using Web.Repository;

namespace Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobsController : ControllerBase
    {
        private readonly IJobService _jobService;

        // 생성자 주입 (DI)
        public JobsController(IJobService jobService)
        {
            _jobService = jobService;
        }

        [HttpGet]
        public async Task<ActionResult<List<JobViewModel>>> GetJobs()
        {
            // 비즈니스 로직 호출
            var result = await _jobService.GetJobListAsync();

            // 결과 반환 (200 OK)
            return Ok(result);
        }
    }
}
