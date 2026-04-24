using System;

namespace HttpMonitoringSystem.Server;

public class LogEntry
{
    public DateTime Timestamp { get; set; }
    public string Method { get; set; } = "";
    public string Url { get; set; } = "";
    public int StatusCode { get; set; }
    public string Body { get; set; } = "";
}