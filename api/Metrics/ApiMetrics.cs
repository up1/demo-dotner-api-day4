using System.Diagnostics;
using Prometheus;

namespace Api.Metrics;

/// <summary>Counts and times every API request, and exposes the result at /metrics.</summary>
public static class ApiMetrics
{
    private const string MetricsPath = "/metrics";

    private static readonly Histogram Duration = Prometheus.Metrics.CreateHistogram(
        "api_request_duration_seconds",
        "Duration of API requests. result is failure for status 400 and above.",
        ["method", "endpoint", "status", "result"],
        new HistogramConfiguration
        {
            Buckets = [0.005, 0.01, 0.025, 0.05, 0.1, 0.25, 0.5, 1, 2.5, 5, 10],
        });

    /// <summary>Call before authentication, so that rejected requests are measured too.</summary>
    public static void UseApiMetrics(this IApplicationBuilder app)
    {
        // Only the request metrics and basic process metrics, not every .NET meter
        Prometheus.Metrics.SuppressDefaultMetrics(new SuppressDefaultMetricOptions
        {
            SuppressMeters = true,
            SuppressEventCounters = true,
        });

        app.Use(MeasureAsync);
    }

    public static void MapApiMetrics(this IEndpointRouteBuilder routes) => routes.MapMetrics(MetricsPath);

    private static async Task MeasureAsync(HttpContext context, RequestDelegate next)
    {
        if (context.Request.Path == MetricsPath)
        {
            await next(context);
            return;
        }

        var start = Stopwatch.GetTimestamp();
        try
        {
            await next(context);
            Record(context, context.Response.StatusCode, start);
        }
        catch (Exception exception)
        {
            // The status code of the response is only set after the exception leaves this middleware
            Record(context, StatusOf(exception, context), start);
            throw;
        }
    }

    private static int StatusOf(Exception exception, HttpContext context) => exception switch
    {
        BadHttpRequestException bad => bad.StatusCode,
        OperationCanceledException when context.RequestAborted.IsCancellationRequested =>
            StatusCodes.Status499ClientClosedRequest,
        _ => StatusCodes.Status500InternalServerError,
    };

    private static void Record(HttpContext context, int status, long start)
    {
        // The route, never the raw path or an unknown method: each label value creates a new time series
        var (method, endpoint) = context.GetEndpoint() is RouteEndpoint route
            ? (context.Request.Method, route.RoutePattern.RawText ?? "unknown")
            : ("other", "unmatched");

        Duration
            .WithLabels(method, endpoint, status.ToString(), status < 400 ? "success" : "failure")
            .Observe(Stopwatch.GetElapsedTime(start).TotalSeconds);
    }
}
