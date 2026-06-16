using GGEduWorker.Core.Data;
using GGEduWorker.Core.Enums;
using GGEduWorker.Core.Repositories;
using GGEduWorker.Infrastructure.Context;
using GGEduWorker.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;

namespace GGEduWorker.Infrastructure.Repositories
{
    public class BookingRepository : GenericRepository<Booking>, IBookingRepository
    {
        public BookingRepository(GGEduContext ggEduContext) : base(ggEduContext)
        {
        }

        public async Task<List<Booking>> GetScheduledCompletedBookingsAsync(
            CancellationToken cancellationToken = default)
        {
            return await _ggEduContext.Bookings
                .Where(c => c.Status == BookingStatus.Scheduled
                && c.AvailabilityCourseSlot.EndAtUtc <= DateTime.UtcNow)
                .ToListAsync(cancellationToken);
        }
    }
}
