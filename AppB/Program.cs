using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenTelemetry()
    .ConfigureResource(r => r.AddService("Service B"))
    .WithMetrics(metrics =>
    {
        metrics.AddAspNetCoreInstrumentation()
               .AddHttpClientInstrumentation()
        ;

    })
    .WithTracing(tracing =>
    {
        tracing.AddAspNetCoreInstrumentation()
               .AddHttpClientInstrumentation()
        // .AddEntityFrameworkCoreInstrdumentation()
        ;
    });

builder.Services.AddLogging(options =>
    options.AddOpenTelemetry(openTelemetry => openTelemetry.AddOtlpExporter()));

builder.Services.AddOpenTelemetry()
    .WithTracing(tracerProviderBuilder => tracerProviderBuilder.AddOtlpExporter())
    .WithMetrics(metricProviderBuilder => metricProviderBuilder.AddOtlpExporter());

// builder.Services.AddHostedService<TimerJob>();

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("hello", () =>
{
    app.Logger.LogInformation("Request from service B");

    return new
    {
        Msg = "World"
    };
});

// app.UseHttpsRedirection();

app.Run();
