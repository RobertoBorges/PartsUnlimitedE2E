using Microsoft.Extensions.Logging;

namespace PartsUnlimitedWebsite.Services
{
    public class TelemetryProvider : ITelemetryProvider
    {
        private readonly ILogger<TelemetryProvider> _logger;

        public TelemetryProvider(ILogger<TelemetryProvider> logger)
        {
            _logger = logger;
        }

        public void TrackTrace(string message)
        {
            _logger.LogInformation("Telemetry Trace: {Message}", message);
        }

        public void TrackEvent(string eventName, Dictionary<string, string>? properties, Dictionary<string, double>? metrics)
        {
            var propertiesLog = properties != null ? string.Join(", ", properties.Select(p => $"{p.Key}={p.Value}")) : "None";
            var metricsLog = metrics != null ? string.Join(", ", metrics.Select(m => $"{m.Key}={m.Value}")) : "None";
            
            _logger.LogInformation("Telemetry Event: {EventName}, Properties: {Properties}, Metrics: {Metrics}", 
                eventName, propertiesLog, metricsLog);
        }
    }
}