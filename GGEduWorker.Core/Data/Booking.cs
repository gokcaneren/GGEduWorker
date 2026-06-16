using GGEduWorker.Core.Enums;

namespace GGEduWorker.Core.Data
{
    public class Booking : BaseEntity
    {
        public BookingStatus Status { get; set; }

        public DateTime? DecisionDate { get; set; }
        public DateTime? CancelledDate { get; set; }
        public DateTime? CompletedDate { get; set; }

        public Guid TeacherId { get; set; }

        public Guid StudentId { get; set; }

        public Guid AvailabilityCourseSlotId { get; set; }
        public virtual AvailabilityCourseSlot AvailabilityCourseSlot { get; set; }
    }
}
