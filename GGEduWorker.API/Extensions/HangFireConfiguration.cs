using GGEduWorker.API.Jobs;
using GGEduWorker.Core.Constants;
using GGEduWorker.Core.Jobs;
using Hangfire;
using Hangfire.PostgreSql;
using Npgsql;

namespace GGEduWorker.API.Extensions
{
    public static class HangFireConfiguration
    {
        public static IServiceCollection BuildHangFireService(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddHangfire(x =>
                x.UsePostgreSqlStorage(opt =>
                {
                    opt.UseNpgsqlConnection(
                        configuration["ConnectionStrings:GGEduDb"]);
                }));

            AddJobs(services);

            services.AddHangfireServer();

            return services;
        }


        private static void AddJobs(this IServiceCollection services)
        {
            services.AddScoped<ISlotGenerator, SlotGenerator>();
            services.AddScoped<IBookingChecker, BookingChecker>();

            //RecurringJob.AddOrUpdate<ISlotGenerator>(
            //    JobContstants.JobWorker.SlotGenerator,
            //    job => job.GenerateSlotsAsync(CancellationToken.None),
            //    Cron.MinuteInterval(30));
        }
    }
}
