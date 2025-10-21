using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddOpenTelemetry()
    .ConfigureResource(r => r.AddService("Service A"))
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

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("world", async () =>
{
    app.Logger.LogInformation("Request from service a");

    using var client = new HttpClient()
    {
        BaseAddress = new(Environment.GetEnvironmentVariable("APPB_URL") ?? "http://localhost:5006")
    };

    var res = await client.GetFromJsonAsync<HelloResponse>("hello");

    return res;
});

// app.UseHttpsRedirection();

app.Run();


record HelloResponse(string msg);
