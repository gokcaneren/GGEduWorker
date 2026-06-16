using GGEduWorker.Core.Enums;

namespace GGEduWorker.Core.Data
{
    public class AvailabilityCourseSlot : BaseEntity
    {
        public DateTime StartAtUtc { get; set; }
        public DateTime EndAtUtc { get; set; }
        public AvailabilityCourseSlotStatus Status { get; set; }

        public Guid TeacherId { get; set; }

        public Guid CourseTemplateId { get; set; }
        public virtual CourseTemplate CourseTemplate { get; set; }

        public Guid TeacherCourseId { get; set; }

        public virtual ICollection<Booking> Bookings { get; set; }
    }
}
