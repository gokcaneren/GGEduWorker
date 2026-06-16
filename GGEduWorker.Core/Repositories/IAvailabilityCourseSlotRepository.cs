using GGEduWorker.Core.Data;
using GGEduWorker.Core.Enums;

namespace GGEduWorker.Core.Repositories;

public interface IAvailabilityCourseSlotRepository : IGenericRepository<AvailabilityCourseSlot>
{
    Task<List<AvailabilityCourseSlot>> GetExistingSlotsAsync(
            Guid courseTemplateId,
            DateTime fromUtc,
            DateTime toUtc,
            CancellationToken cancellationToken = default);

    Task<AvailabilityCourseSlot?> GetLastSlotAsync(
        Guid courseTemplateId,
        CancellationToken cancellationToken = default);
}
