using GGEduWorker.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using GGEduWorker.Core.Data;
using GGEduWorker.Core.Repositories;
using GGEduWorker.Core.Enums;
using GGEduWorker.Infrastructure.Extensions;

namespace GGEduWorker.Infrastructure.Repositories
{
    public class AvailabilityCourseSlotRepository : GenericRepository<AvailabilityCourseSlot>, IAvailabilityCourseSlotRepository
    {
        public AvailabilityCourseSlotRepository(GGEduContext ggEduContext) : base(ggEduContext)
        {
        }

        public async Task<List<AvailabilityCourseSlot>> GetExistingSlotsAsync(
            Guid courseTemplateId,
            DateTime fromDate,
            DateTime toDate,
            CancellationToken cancellationToken = default)
        {
            fromDate = DateTime.SpecifyKind(fromDate, DateTimeKind.Utc);
            toDate = DateTime.SpecifyKind(toDate, DateTimeKind.Utc);

            return await _ggEduContext.AvailabilityCourseSlots
            .Where(c =>
            c.CourseTemplateId.Equals(courseTemplateId) &&
            c.StartAtUtc >= fromDate &&
            c.EndAtUtc <= toDate)
            .ToListAsync(cancellationToken);
        }

        public async Task<AvailabilityCourseSlot?> GetLastSlotAsync(
            Guid courseTemplateId,
            CancellationToken cancellationToken = default)
        {
            return await _ggEduContext.AvailabilityCourseSlots
            .Where(x => x.CourseTemplateId == courseTemplateId)
            .OrderByDescending(x => x.StartAtUtc)
            .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
