using GGEduWorker.Core.Repositories;
using GGEduWorker.Core.UnitOfWorks;
using GGEduWorker.Infrastructure.Context;
using GGEduWorker.Infrastructure.Repositories;
using GGEduWorker.Infrastructure.UnitOfWorks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace GGEduWorker.Infrastructure.Extensions
{
    public static class InfrastructureBuilder
    {
        public static IServiceCollection BuildInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IAvailabilityCourseSlotRepository, AvailabilityCourseSlotRepository>();
            services.AddScoped<IBookingRepository, BookingRepository>();
            services.AddScoped<ICourseTemplateRepository, CourseTemplateRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddDbContext<GGEduContext>((serviceProvider, options) =>
                options.UseNpgsql(configuration["ConnectionStrings:GGEduDb"], c =>
                c.MigrationsAssembly(Assembly.GetAssembly(typeof(GGEduContext))!.GetName().Name)));

            return services;
        }
    }
}
