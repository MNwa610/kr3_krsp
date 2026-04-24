using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using HttpMonitoringSystem.Client;
using HttpMonitoringSystem.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace HttpMonitoringSystem;

public partial class MainWindow : Window
{
    private HttpServer? _server;
    private readonly HttpClientService _client = new();
    private CancellationTokenSource? _statsUpdateCts;

    public MainWindow()
    {
        InitializeComponent();
    }

    private async void StartServer_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            int port = int.Parse(PortBox.Text!);

            _server = new HttpServer(port);

            _server.OnLog += log =>
            {
                Dispatcher.UIThread.Post(() =>
                {
                    LogsBox.Text +=
                        $"[{log.Timestamp:HH:mm:ss}] {log.Method} | {log.StatusCode} | {log.Url}\n";
                    LogsBox.CaretIndex = LogsBox.Text.Length;
                });
            };

            // Start server on background thread
            _server.Start();
            
            // Wait for server to be ready
            await _server.Ready;

            // Start stats update loop
            _statsUpdateCts = new CancellationTokenSource();
            _ = UpdateStatsAsync(_statsUpdateCts.Token);

            PortBox.IsEnabled = false;
            LogsBox.Text += "[SERVER STARTED]\n";
        }
        catch (Exception ex)
        {
            LogsBox.Text = $"Error: {ex.Message}\n";
        }
    }

    private void StopServer_Click(object? sender, RoutedEventArgs e)
    {
        if (_server?.IsRunning ?? false)
        {
            _server.Stop();
            _statsUpdateCts?.Cancel();
            PortBox.IsEnabled = true;
            LogsBox.Text += "\n[SERVER STOPPED]\n";
        }
    }

    private async Task UpdateStatsAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested && _server != null)
        {
            try
            {
                var stats = _server.Statistics;
                
                await Dispatcher.UIThread.InvokeAsync(() =>
                {
                    StatsGetCount.Text = stats.GetCount.ToString();
                    StatsPostCount.Text = stats.PostCount.ToString();
                    StatsAvgTime.Text = $"{stats.AverageTime:F2} ms";
                    StatsUptime.Text = $"{stats.Uptime.Hours:D2}:{stats.Uptime.Minutes:D2}:{stats.Uptime.Seconds:D2}";
                    
                    StatsSuccess.Text = stats.SuccessCount.ToString();
                    StatsRedirect.Text = stats.RedirectCount.ToString();
                    StatsClientError.Text = stats.ClientErrorCount.ToString();
                    StatsServerError.Text = stats.ServerErrorCount.ToString();

                    // Update requests per minute
                    var rpd = stats.GetRequestsPerMinute(10);
                    RequestsPerMinuteBox.Text = string.Join("\n", 
                        rpd.Select(x => $"{x.minute:HH:mm} - {x.count} requests"));
                });

                await Task.Delay(1000, cancellationToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                await Dispatcher.UIThread.InvokeAsync(() =>
                {
                    LogsBox.Text += $"Stats update error: {ex.Message}\n";
                });
                break;
            }
        }
    }

    private async void SendRequest_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            var method =
                ((ComboBoxItem)MethodBox.SelectedItem!).Content!.ToString()!;

            var response = await _client.SendAsync(
                UrlBox.Text!,
                method,
                BodyBox.Text ?? "");

            ResponseBox.Text = response;
        }
        catch (Exception ex)
        {
            ResponseBox.Text = $"Error: {ex.Message}";
        }
    }

    private void ApplyFilter_Click(object? sender, RoutedEventArgs e)
    {
        if (_server == null) return;

        try
        {
            var methodItem = FilterMethodBox.SelectedItem as ComboBoxItem;
            var statusItem = FilterStatusBox.SelectedItem as ComboBoxItem;
            
            if (methodItem?.Content == null || statusItem?.Content == null) return;

            var methodFilter = methodItem.Content.ToString() ?? "";
            var statusFilter = statusItem.Content.ToString() ?? "";

            string? method = methodFilter == "All" ? null : methodFilter;
            int? status = statusFilter == "All" ? null : (int.TryParse(statusFilter, out var code) ? code : null);

            var logs = _server.Statistics.GetFilteredLogs(method, status, 50);

            FilteredLogsBox.Text = string.Join("\n",
                logs.Select(l => $"[{l.Timestamp:HH:mm:ss}] {l.Method} | {l.StatusCode} | {l.Url}"));
        }
        catch (Exception ex)
        {
            FilteredLogsBox.Text = $"Filter error: {ex.Message}";
        }
    }
}