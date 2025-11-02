using Quartz;
using StatusCodeTeacher.Jobs;
using StatusCodeTeacher.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Register AI Service
builder.Services.AddSingleton(new StatusCodeAIService(
    builder.Configuration["Anthropic:ApiKey"]
));

// Register Discord Service
builder.Services.AddSingleton(new DiscordService(
    builder.Configuration["Discord:WebhookUrl"]
));

// Register Quartz
builder.Services.AddQuartz(q =>
{
    q.UseMicrosoftDependencyInjectionJobFactory();

    var jobKey = new JobKey("DailyStatusCodeJob");
    q.AddJob<DailyStatusCodeJob>(opts => opts.WithIdentity(jobKey));

    q.AddTrigger(opts => opts
        .ForJob(jobKey)
        .WithIdentity("DailyStatusCodeJob-trigger")
        .WithCronSchedule("0 0 9 * * ?")); // Every day at 9 AM
});

builder.Services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();