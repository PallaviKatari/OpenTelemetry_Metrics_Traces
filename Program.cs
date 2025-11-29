using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

var builder = WebApplication.CreateBuilder(args);

// -------- LOGS ----------
builder.Logging.ClearProviders();
builder.Logging.AddOpenTelemetry(o =>
{
    o.IncludeScopes = true;
    o.ParseStateValues = true;

    // Export logs to console + OTLP
    o.AddConsoleExporter();
    o.AddOtlpExporter();
});

// -------- TRACES & METRICS ----------
builder.Services.AddOpenTelemetry()
    .ConfigureResource(r => r.AddService("MyDotNet9Service"))
    //Check in console
    .WithTracing(t =>
    {
        t.AddAspNetCoreInstrumentation();
        t.AddHttpClientInstrumentation();
        t.AddConsoleExporter();   // see traces in console
        t.AddOtlpExporter();      // send to OTel collector / Jaeger / etc.
    })

    //https://localhost:7105/metrics
    .WithMetrics(m =>
    {
        m.AddAspNetCoreInstrumentation();
        m.AddHttpClientInstrumentation();
        m.AddRuntimeInstrumentation();

        m.AddPrometheusExporter(); // exposes /metrics for Prometheus
    });

var app = builder.Build();

app.MapGet("/", () => "Hello with OpenTelemetry!");

app.MapPrometheusScrapingEndpoint(); // for Prometheus

app.Run();
