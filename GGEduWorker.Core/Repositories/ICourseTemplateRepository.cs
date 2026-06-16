using GGEduWorker.Core.Data;

namespace GGEduWorker.Core.Repositories
{
    public interface ICourseTemplateRepository : IGenericRepository<CourseTemplate>
    {
        Task<List<CourseTemplate>> GetAutoGenerateTemplatesAsync(
            CancellationToken cancellationToken = default);
    }
}
