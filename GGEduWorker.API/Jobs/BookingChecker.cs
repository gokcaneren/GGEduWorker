using GGEduWorker.Core.Enums;
using GGEduWorker.Core.Jobs;
using GGEduWorker.Core.Repositories;
using GGEduWorker.Core.UnitOfWorks;
using GGEduWorker.Infrastructure.Extensions;

namespace GGEduWorker.API.Jobs
{
    public class BookingChecker : IBookingChecker
    {
        private readonly IBookingRepository _bookingRepository;

        private readonly IUnitOfWork _unitOfWork;
        public BookingChecker(
            IBookingRepository bookingRepository,
            IUnitOfWork unitOfWork)
        {
            _bookingRepository = bookingRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task CompleteExpiredBookingsAsync(
            CancellationToken cancellationToken = default)
        {
            var nowUTC = DateTime.UtcNow;

            var expiredBookings = await _bookingRepository.GetScheduledCompletedBookingsAsync(cancellationToken);

            if (expiredBookings.IsNullOrEmpty())
            {
                return;
            }

            foreach (var expiredBooking in expiredBookings)
            {
                expiredBooking.Status = BookingStatus.Completed;
                expiredBooking.CompletedDate = nowUTC;
            }
            
            await _unitOfWork.CommitAsync(cancellationToken);
        }
    }
}
