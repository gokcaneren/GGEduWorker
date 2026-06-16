using GGEduWorker.Core.Data;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace GGEduWorker.Infrastructure.Context
{
    public class GGEduContext : DbContext
    {
        public GGEduContext(DbContextOptions<GGEduContext> options) : base(options)
        {
            
        }

        public DbSet<CourseTemplate> CourseTemplates { get; set; }
        public DbSet<TeacherCourse> TeacherCourses { get; set; }
        public DbSet<AvailabilityCourseSlot> AvailabilityCourseSlots { get; set; }
        public DbSet<Booking> Bookings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            base.OnModelCreating(modelBuilder);
        }
    }
}
