using HttpMonitoringSystem.Client;
using HttpMonitoringSystem.Server;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HttpMonitoringSystem;

public class ServerTest
{
    // Run this test with: dotnet run --project HttpMonitoringSystem -c Debug
    // Change StartupObject in .csproj to: <StartupObject>HttpMonitoringSystem.ServerTest</StartupObject>
    public static async Task RunTest(string[] args)
    {
        Console.WriteLine("Starting HTTP Server Test...");

        // Create and start server
        var server = new HttpServer(5000);
        var callCount = 0;

        server.OnLog += log =>
        {
            callCount++;
            Console.WriteLine($"[LOG {callCount}] {log.Timestamp:HH:mm:ss} | {log.Method} | {log.StatusCode} | {log.Url}");
        };

        server.Start();
        Console.WriteLine("Server started on port 5000");
        
        // Wait for server to be ready
        try
        {
            await server.Ready;
            Console.WriteLine("Server is ready");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Server failed to start: {ex.Message}");
            return;
        }

        Console.WriteLine("Waiting for requests...\n");

        // Create client and send test requests
        var client = new HttpClientService();
        await Task.Delay(500);

        try
        {
            // Test 1: GET request
            Console.WriteLine("\n--- Test 1: GET Request ---");
            var response = await client.SendAsync("http://localhost:5000/", "GET", "");
            Console.WriteLine("Response: " + response);

            // Test 2: POST request
            Console.WriteLine("\n--- Test 2: POST Request ---");
            var postResponse = await client.SendAsync(
                "http://localhost:5000/",
                "POST",
                "{ \"message\": \"Hello World\" }");
            Console.WriteLine("Response: " + postResponse);

            // Test 3: Another POST
            Console.WriteLine("\n--- Test 3: Another POST Request ---");
            var postResponse2 = await client.SendAsync(
                "http://localhost:5000/",
                "POST",
                "{ \"message\": \"Second Message\" }");
            Console.WriteLine("Response: " + postResponse2);

            // Display stats
            Console.WriteLine("\n--- Server Statistics ---");
            var stats = server.Statistics;
            Console.WriteLine($"Total Requests: {stats.TotalRequests}");
            Console.WriteLine($"GET Requests: {stats.GetCount}");
            Console.WriteLine($"POST Requests: {stats.PostCount}");
            Console.WriteLine($"Average Response Time: {stats.AverageTime:F2} ms");
            Console.WriteLine($"Uptime: {stats.Uptime}");
            Console.WriteLine($"Success (2xx): {stats.SuccessCount}");
            Console.WriteLine($"Redirects (3xx): {stats.RedirectCount}");
            Console.WriteLine($"Client Errors (4xx): {stats.ClientErrorCount}");
            Console.WriteLine($"Server Errors (5xx): {stats.ServerErrorCount}");

            Console.WriteLine("\n--- Requests Per Minute (last 10 minutes) ---");
            var rpm = stats.GetRequestsPerMinute(10);
            foreach (var (minute, count) in rpm)
            {
                Console.WriteLine($"{minute:HH:mm} - {count} requests");
            }

            Console.WriteLine("\n--- Filtered Logs (GET only) ---");
            var getLogs = stats.GetFilteredLogs("GET", null, 10);
            foreach (var log in getLogs)
            {
                Console.WriteLine($"[{log.Timestamp:HH:mm:ss}] {log.Method} | {log.StatusCode}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
            server.Stop();
            Console.WriteLine("\nServer stopped");
        }
    }
}
