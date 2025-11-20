using Web.Models;

namespace Web.Repository
{
    public interface IJobService
    {
        Task<List<JobViewModel>> GetJobListAsync();
    }
}
