namespace GGEduWorker.Core.Jobs
{
    public interface ISlotGenerator
    {
        Task GenerateSlotsAsync(
            CancellationToken cancellationToken = default);
    }
}
