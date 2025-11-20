using Web.Models;

namespace Web.Repository
{
    public interface ICommandService
    {
        Task<Guid> CreateCommandAsync(string deviceCode, string commandName, object? args = null, Guid? relatedJobId = null);
        Task<List<CommandViewModel>> GetCommandListAsync(int limit = 100);
    }
}