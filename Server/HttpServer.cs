using HttpMonitoringSystem.Models;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace HttpMonitoringSystem.Server;

public class HttpServer
{
    private readonly HttpListener _listener = new();
    private readonly ConcurrentBag<MessageModel> _messages = new();
    private readonly ServerStatistics _stats = new();
    private CancellationTokenSource? _cancellationSource;
    private Task? _serverTask;
    private readonly TaskCompletionSource<bool> _readyCompletion = new();

    public event Action<LogEntry>? OnLog;
    public ServerStatistics Statistics => _stats;
    public bool IsRunning => _serverTask != null && !_serverTask.IsCompleted;
    public Task Ready => _readyCompletion.Task;

    public HttpServer(int port)
    {
        _listener.Prefixes.Add($"http://localhost:{port}/");
    }

    public void Start()
    {
        if (_serverTask != null && !_serverTask.IsCompleted)
            return;

        _cancellationSource = new CancellationTokenSource();
        _serverTask = RunServerAsync(_cancellationSource.Token);
    }

    private async Task RunServerAsync(CancellationToken cancellationToken)
    {
        try
        {
            _listener.Start();
            _readyCompletion.SetResult(true);

            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    // Use a simple approach with timeout wrapped around GetContextAsync
                    using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                    cts.CancelAfter(TimeSpan.FromSeconds(1));

                    try
                    {
                        var context = await _listener.GetContextAsync();
                        _ = ProcessAsync(context);
                    }
                    catch (OperationCanceledException)
                    {
                        // Timeout, continue loop
                        if (cancellationToken.IsCancellationRequested)
                            break;
                    }
                }
                catch (Exception)
                {
                    if (cancellationToken.IsCancellationRequested)
                        break;
                    // Continue on other exceptions silently
                }
            }
        }
        catch (Exception ex)
        {
            if (!_readyCompletion.Task.IsCompleted)
                _readyCompletion.SetException(ex);
        }
        finally
        {
            try
            {
                _listener.Stop();
                _listener.Close();
            }
            catch { }
        }
    }

    public async Task StartAsync()
    {
        await Ready;
    }

    public void Stop()
    {
        _cancellationSource?.Cancel();
    }

    private async Task ProcessAsync(HttpListenerContext context)
    {
        var sw = Stopwatch.StartNew();
        var req = context.Request;
        var res = context.Response;

        string body = "";
        using (var reader = new StreamReader(req.InputStream))
        {
            body = await reader.ReadToEndAsync();
        }

        if (req.HttpMethod == "GET")
        {
            var result = new
            {
                status = "Running",
                getRequests = _stats.GetCount,
                postRequests = _stats.PostCount,
                avgTimeMs = _stats.AverageTime
            };

            var json = JsonSerializer.Serialize(result);
            var buffer = Encoding.UTF8.GetBytes(json);

            res.ContentType = "application/json";
            res.StatusCode = 200;
            await res.OutputStream.WriteAsync(buffer);
        }
        else if (req.HttpMethod == "POST")
        {
            var msg = JsonSerializer.Deserialize<MessageModel>(body);
            if (msg != null)
            {
                msg.Id = Guid.NewGuid();
                msg.CreatedAt = DateTime.Now;
                _messages.Add(msg);

                var json = JsonSerializer.Serialize(new { id = msg.Id });
                var buffer = Encoding.UTF8.GetBytes(json);

                res.ContentType = "application/json";
                res.StatusCode = 201;
                await res.OutputStream.WriteAsync(buffer);
            }
        }

        sw.Stop();
        _stats.Add(req.HttpMethod, sw.ElapsedMilliseconds, res.StatusCode);

        var log = new LogEntry
        {
            Timestamp = DateTime.Now,
            Method = req.HttpMethod,
            Url = req.Url?.ToString() ?? "",
            StatusCode = res.StatusCode,
            Body = body
        };

        File.AppendAllText("logs.txt",
            $"{log.Timestamp} | {log.Method} | {log.StatusCode} | {log.Body}\n");

        OnLog?.Invoke(log);

        res.Close();
    }
}