using GGEduWorker.Core.Data;
using GGEduWorker.Core.Enums;

namespace GGEduWorker.Core.Repositories
{
    public interface IBookingRepository : IGenericRepository<Booking>
    {
        Task<List<Booking>> GetScheduledCompletedBookingsAsync(
            CancellationToken cancellationToken = default);
    }
}
