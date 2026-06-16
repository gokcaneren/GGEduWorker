namespace GGEduWorker.Core.Jobs
{
    public interface IBookingChecker
    {
        Task CompleteExpiredBookingsAsync(
            CancellationToken cancellationToken = default);
    }
}
