using GGEduWorker.Core.Enums;

namespace GGEduWorker.Core.Data
{
    public class TeacherCourse : BaseEntity
    {
        public decimal Price { get; set; }
        public int DurationMinutes { get; set; }
        public Currencies Currency { get; set; } 

        public Guid TeacherId { get; set; }

        public Guid CourseId { get; set; }
    }
}
