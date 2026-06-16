using GGEduWorker.Core.Data;
using GGEduWorker.Core.Enums;
using GGEduWorker.Core.Jobs;
using GGEduWorker.Core.Repositories;
using GGEduWorker.Core.UnitOfWorks;
using GGEduWorker.Infrastructure.Extensions;
using System.Net;

namespace GGEduWorker.API.Jobs
{
    public class SlotGenerator : ISlotGenerator
    {
        private readonly IAvailabilityCourseSlotRepository _availabilityCourseSlotRepository;
        private readonly ICourseTemplateRepository _courseTemplateRepository;

        private readonly IUnitOfWork _unitOfWork;

        public SlotGenerator(
            IAvailabilityCourseSlotRepository availabilityCourseSlotRepository,
            ICourseTemplateRepository courseTemplateRepository,
            IUnitOfWork unitOfWork)
        {
            _availabilityCourseSlotRepository = availabilityCourseSlotRepository;
            _courseTemplateRepository = courseTemplateRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task GenerateSlotsAsync(
            CancellationToken cancellationToken = default)
        {
            var templates =
            await _courseTemplateRepository.GetAutoGenerateTemplatesAsync(
                cancellationToken);

            foreach (var template in templates)
            {
                await GenerateSlotsForTemplateAsync(
                    template.Id,
                    cancellationToken);
            }
        }

        private async Task GenerateSlotsForTemplateAsync(
        Guid courseTemplateId,
        CancellationToken cancellationToken = default)
        {
            var courseTemplate =
                await _courseTemplateRepository
                    .GetByIdAsync(courseTemplateId, cancellationToken);

            if (courseTemplate == null)
            {
                return;
            }

            await _courseTemplateRepository.LoadNavigationPropertyAsync(courseTemplate, c => c.TeacherCourse);

            var lastSlot =
                await _availabilityCourseSlotRepository
                    .GetLastSlotAsync(courseTemplate.Id, cancellationToken);

            var fromDate = lastSlot != null
                    ? DateOnly.FromDateTime(lastSlot.StartAtUtc).AddDays(1)
                    : DateOnly.FromDateTime(DateTime.UtcNow);

            var toDate = DateOnly.FromDateTime(DateTime.UtcNow)
                    .AddDays(courseTemplate.GenerateDaysAhead);

            CheckEffectiveDates(courseTemplate, fromDate, toDate);
            
            if (fromDate > toDate)
            {
                return;
            }

            await GenerateSlotsInternalAsync(
                courseTemplate,
                fromDate,
                toDate,
                cancellationToken);
        }

        private async Task GenerateSlotsInternalAsync(
            CourseTemplate courseTemplate,
            DateOnly fromDate,
            DateOnly toDate,
            CancellationToken cancellationToken = default)
        {
            // TODO: İleride bu method üzerinde iyileştirmeler yapılmalı!! Slot oluştururken ders dakikası uygunluğuna dikkat edilmeli.

            var courseDurationMinutes = courseTemplate.TeacherCourse.DurationMinutes;
            var timeZone = TimeZoneInfo.FindSystemTimeZoneById(courseTemplate.TimeZoneId);

            var slotsToCreate = new List<AvailabilityCourseSlot>();

            var existingSlots = await _availabilityCourseSlotRepository.GetExistingSlotsAsync(
                courseTemplate.Id,
                fromDate.ToDateTime(TimeOnly.MinValue),
                toDate.ToDateTime(TimeOnly.MaxValue), cancellationToken);

            for (var currentDate = fromDate;
                currentDate <= toDate;
                currentDate = currentDate.AddDays(1))
            {
                if (currentDate.DayOfWeek != courseTemplate.DayOfWeek)
                {
                    continue;
                }

                // Local datetime
                var localStart = currentDate.ToDateTime(TimeOnly.FromTimeSpan(courseTemplate.StartLocalTime));

                var localEnd = currentDate.ToDateTime(TimeOnly.FromTimeSpan(courseTemplate.EndLocalTime));

                var currentSlotStart = localStart;

                while (currentSlotStart.AddMinutes(courseDurationMinutes) <= localEnd)
                {
                    var currentSlotEnd = currentSlotStart.AddMinutes(courseDurationMinutes);

                    // UTC Convert
                    var utcStart = TimeZoneInfo.ConvertTimeToUtc(currentSlotStart, timeZone);

                    var utcEnd = TimeZoneInfo.ConvertTimeToUtc(currentSlotEnd, timeZone);

                    var hasOverlap = existingSlots.Any(c =>
                        utcStart < c.EndAtUtc &&
                        utcEnd > c.StartAtUtc);
                    var hasOverlapInMemory = slotsToCreate.Any(c =>
                        utcStart < c.EndAtUtc &&
                        utcEnd > c.StartAtUtc);

                    // Duplicate Skip
                    if (!hasOverlap && !hasOverlapInMemory)
                    {
                        slotsToCreate.Add(new AvailabilityCourseSlot
                        {
                            TeacherId = courseTemplate.TeacherId,
                            TeacherCourseId = courseTemplate.TeacherCourseId,
                            CourseTemplateId = courseTemplate.Id,
                            StartAtUtc = utcStart,
                            EndAtUtc = utcEnd,
                            Status = AvailabilityCourseSlotStatus.Available
                        });
                    }

                    currentSlotStart = currentSlotEnd;
                }
            }

            if (!slotsToCreate.IsNullOrEmpty())
            {
                await _availabilityCourseSlotRepository.CreateRangeAsync(slotsToCreate, cancellationToken);
                await _unitOfWork.CommitAsync(cancellationToken);
            }


        }

        private static void CheckEffectiveDates(
            CourseTemplate courseTemplate,
            DateOnly fromDate,
            DateOnly toDate)
        {
            if (courseTemplate.EffectiveFrom.HasValue)
            {
                fromDate = courseTemplate.EffectiveFrom.Value;
            }

            if (courseTemplate.EffectiveTo.HasValue)
            {
                toDate = courseTemplate.EffectiveTo.Value;
            }
        }
    }
}
