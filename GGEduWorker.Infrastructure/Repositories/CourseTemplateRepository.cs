using GGEduWorker.Core.Data;
using GGEduWorker.Core.Repositories;
using GGEduWorker.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace GGEduWorker.Infrastructure.Repositories
{
    public class CourseTemplateRepository : GenericRepository<CourseTemplate>, ICourseTemplateRepository
    {
        public CourseTemplateRepository(GGEduContext ggEduContext) : base(ggEduContext)
        {
        }

        public async Task<List<CourseTemplate>> GetAutoGenerateTemplatesAsync(
            CancellationToken cancellationToken = default)
        {
            return await _ggEduContext.CourseTemplates
            .Where(x =>
            x.IsActive && x.AutoGenerateSlots)
            .ToListAsync(cancellationToken);
        }
    }
}
