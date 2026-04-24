using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace HttpMonitoringSystem.Server;

public class ServerStatistics
{
    private int _getCount;
    private int _postCount;
    private long _totalTime;
    private int _successCount; // 200-299
    private int _redirectCount; // 300-399
    private int _clientErrorCount; // 400-499
    private int _serverErrorCount; // 500-599
    private readonly ConcurrentBag<RequestRecord> _requestHistory = new();

    public int GetCount => _getCount;
    public int PostCount => _postCount;
    public int TotalRequests => _getCount + _postCount;
    public int SuccessCount => _successCount;
    public int RedirectCount => _redirectCount;
    public int ClientErrorCount => _clientErrorCount;
    public int ServerErrorCount => _serverErrorCount;

    public double AverageTime =>
        TotalRequests == 0
            ? 0
            : _totalTime / (double)TotalRequests;

    public DateTime StartTime { get; } = DateTime.Now;
    public TimeSpan Uptime => DateTime.Now - StartTime;

    public void Add(string method, long ms, int statusCode = 200)
    {
        if (method == "GET")
            Interlocked.Increment(ref _getCount);
        else if (method == "POST")
            Interlocked.Increment(ref _postCount);

        Interlocked.Add(ref _totalTime, ms);
        
        // Track status code
        if (statusCode >= 200 && statusCode < 300)
            Interlocked.Increment(ref _successCount);
        else if (statusCode >= 300 && statusCode < 400)
            Interlocked.Increment(ref _redirectCount);
        else if (statusCode >= 400 && statusCode < 500)
            Interlocked.Increment(ref _clientErrorCount);
        else if (statusCode >= 500)
            Interlocked.Increment(ref _serverErrorCount);

        _requestHistory.Add(new RequestRecord 
        { 
            Timestamp = DateTime.Now, 
            Method = method, 
            StatusCode = statusCode,
            DurationMs = ms
        });
    }

    public IEnumerable<(DateTime minute, int count)> GetRequestsPerMinute(int minutes = 60)
    {
        var now = DateTime.Now;
        var records = _requestHistory
            .Where(r => r.Timestamp >= now.AddMinutes(-minutes))
            .GroupBy(r => new DateTime(r.Timestamp.Year, r.Timestamp.Month, r.Timestamp.Day, r.Timestamp.Hour, r.Timestamp.Minute, 0))
            .OrderBy(g => g.Key)
            .Select(g => (g.Key, g.Count()))
            .ToList();
        
        return records;
    }

    public IEnumerable<LogEntry> GetFilteredLogs(string? method = null, int? statusCode = null, int limit = 100)
    {
        var query = _requestHistory.AsEnumerable();
        
        if (!string.IsNullOrEmpty(method))
            query = query.Where(r => r.Method == method);
        
        if (statusCode.HasValue)
            query = query.Where(r => r.StatusCode == statusCode);
        
        return query
            .OrderByDescending(r => r.Timestamp)
            .Take(limit)
            .Select(r => new LogEntry 
            { 
                Timestamp = r.Timestamp, 
                Method = r.Method, 
                StatusCode = r.StatusCode,
                Url = "" // Will be set by caller if needed
            })
            .ToList();
    }

    public class RequestRecord
    {
        public DateTime Timestamp { get; set; }
        public string Method { get; set; } = "";
        public int StatusCode { get; set; }
        public long DurationMs { get; set; }
    }
}