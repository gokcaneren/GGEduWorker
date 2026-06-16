using GGEduWorker.API.Extensions;
using GGEduWorker.Core.Constants;
using GGEduWorker.Core.Jobs;
using GGEduWorker.Infrastructure.Extensions;
using Hangfire;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.BuildInfrastructureServices(builder.Configuration);
builder.Services.BuildHangFireService(builder.Configuration);

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
    {
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer"
    });

    options.AddSecurityRequirement((document) => new OpenApiSecurityRequirement()
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var recurringJobManager =
        scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();

    recurringJobManager.AddOrUpdate<ISlotGenerator>(
        JobContstants.JobWorker.SlotGenerator,
        x => x.GenerateSlotsAsync(CancellationToken.None),
        Cron.MinuteInterval(30));

    RecurringJob.AddOrUpdate<IBookingChecker>(
        JobContstants.JobWorker.BookingChecker,
        x => x.CompleteExpiredBookingsAsync(),
        Cron.MinuteInterval(5));
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapOpenApi();
}

app.UseHangfireDashboard("/dashboard");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
