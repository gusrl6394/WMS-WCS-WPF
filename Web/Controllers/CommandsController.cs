using Microsoft.AspNetCore.Mvc;
using Web.Models;
using Web.Service;

namespace Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommandsController : ControllerBase
    {
        private readonly CommandService _commandService;

        public CommandsController(CommandService commandService)
        {
            _commandService = commandService;
        }

        /// <summary>
        /// 명령어 목록 조회 (기본 최신 100건)
        /// GET: api/commands?limit=50
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<CommandViewModel>>> GetList([FromQuery] int limit = 100)
        {
            var result = await _commandService.GetCommandListAsync(limit);
            return Ok(result);
        }
    }
}
