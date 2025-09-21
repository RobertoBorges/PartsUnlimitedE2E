namespace PartsUnlimitedWebsite.Services
{
    public interface ITelemetryProvider
    {
        void TrackTrace(string message);
        void TrackEvent(string eventName, Dictionary<string, string>? properties, Dictionary<string, double>? metrics);
    }
}