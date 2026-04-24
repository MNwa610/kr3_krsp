# HTTP Monitoring System - Avalonia Application

## Overview
This is a complete HTTP Monitoring System built with Avalonia (cross-platform .NET UI framework). The application works as both an HTTP server and client, with comprehensive monitoring, logging, and analytics capabilities.

## 📋 Documentation

- **[README.md](README.md)** - This file, project overview and architecture
- **[TESTING.md](TESTING.md)** - Comprehensive testing guide with 17 test cases
  - Functional tests
  - Integration tests
  - Performance tests
  - Error handling tests
  - UI tests
  - Testing checklist

## Features Implemented

### 1. HTTP Server
- **Port Configuration**: Configurable port through UI
- **GET Requests**: Returns server statistics (request counts, average response time)
- **POST Requests**: Accepts JSON data and returns unique message IDs
- **Multi-threaded Processing**: Handles concurrent requests efficiently
- **Graceful Shutdown**: Can be stopped from the UI with proper resource cleanup

### 2. HTTP Client
- **URL Configuration**: Input field for target URL
- **Method Selection**: Choose between GET and POST requests
- **Request Body Editor**: JSON editor for POST request bodies
- **Response Display**: Shows formatted HTTP responses
- **Smart Timeouts**: 5-second timeout to prevent hanging

### 3. Monitoring & Analytics
- **Real-time Statistics**:
  - Total, GET, and POST request counts
  - Average response time in milliseconds
  - Server uptime display
  
- **Status Code Distribution**:
  - Success responses (2xx)
  - Redirects (3xx)
  - Client errors (4xx)
  - Server errors (5xx)

- **Peak Load Tracking**:
  - Requests per minute graphs (last 10 minutes)
  - Historical tracking of all requests

- **Log Filtering**:
  - Filter by request method (GET/POST)
  - Filter by HTTP status code
  - Display formatted logs with timestamps

### 4. Logging System
- **File Logging**: All requests logged to `logs.txt`
- **UI Logging**: Real-time display in the application
- **Detailed Information**: Timestamp, method, status code, and URL

---

## 🎨 Enhanced User Interface

The new UI features:
- **Color-coded sections** with emoji icons for easy navigation
- **4-panel layout**:
  - 🖥️ Server panel (top-left) - port config, server control, logs
  - 📡 Client panel (top-center) - request builder and response viewer
  - 📈 Analytics panel (top-right) - status distribution tracking
  - 🔍 Filtering panel (bottom, full-width) - log filtering and results

- **Professional styling**:
  - White cards with subtle shadows
  - Light background (#F5F5F5)
  - Intuitive color coding (blue for GET, purple for POST, etc.)
  - Russian language labels for better usability
  - Proper spacing and typography hierarchy

---

## Project Structure

```
HttpMonitoringSystem/
├── Server/
│   ├── HttpServer.cs          - Main HTTP server implementation
│   ├── ServerStatistics.cs    - Statistics tracking and filtering
│   └── LogEntry.cs            - Log entry model
├── Client/
│   └── HttpClientService.cs   - HTTP client service
├── Models/
│   └── MessageModel.cs        - Message data model
├── MainWindow.axaml           - UI layout (XAML) - Enhanced!
├── MainWindow.axaml.cs        - UI code-behind
├── App.axaml / App.axaml.cs  - Application setup
├── Program.cs                 - Entry point
├── ServerTest.cs              - Optional test harness
├── README.md                  - Project documentation
├── TESTING.md                 - Testing guide (NEW!)
└── logs.txt                   - Request logs (generated at runtime)
```

---

## Building & Running

### Prerequisites
- .NET 9.0 SDK installed
- Avalonia compatible system (Windows, Linux, macOS)

### Build
```bash
dotnet build
```

### Run GUI Application
```bash
dotnet run
```

### Run Console Tests
```bash
# Edit HttpMonitoringSystem.csproj to set:
# <StartupObject>HttpMonitoringSystem.ServerTest</StartupObject>
# Then run:
dotnet run
```

---

## Usage Guide

### Starting the Server
1. Enter a port number (default: 5000)
2. Click "▶ Запустить" (Start Server)
3. The server will display "[SERVER STARTED]" when ready
4. Statistics will update in real-time

### Sending Requests
1. Enter the target URL (e.g., `http://localhost:5000/`)
2. Select method (GET или POST)
3. For POST: Enter JSON body
4. Click "📤 Отправить запрос" (Send Request)
5. View response in the Response box

### Filtering Logs
1. Select method filter (Все/GET/POST)
2. Select status code filter (Все/200/201/400/500)
3. Click "🔎 Применить фильтр" (Apply Filter)
4. Filtered logs appear in the bottom panel

### Stopping the Server
- Click "⏹ Остановить" (Stop Server) button
- Server will gracefully shutdown
- Port becomes available again

---

## API Endpoints

### GET /
```json
{
  "status": "Running",
  "getRequests": 5,
  "postRequests": 3,
  "avgTimeMs": 15.5
}
```

### POST /
Request body:
```json
{
  "message": "Your message here"
}
```

Response:
```json
{
  "id": "550e8400-e29b-41d4-a716-446655440000"
}
```

---

## Technical Details

### Threading Model
- Server runs on a background thread using `CancellationToken`
- UI updates are marshaled to the main thread using `Dispatcher`
- Stats are updated every 1 second via async task

### Error Handling
- Connection timeouts: 5 seconds
- Invalid filters handled gracefully
- Server shutdown is atomic and safe

### Performance
- Non-blocking async/await pattern
- Efficient request tracking using `ConcurrentBag`
- Minimal allocations during request processing

---

## Testing

Comprehensive testing documentation is available in [TESTING.md](TESTING.md).

Quick start:
1. Read TESTING.md for detailed test cases
2. Follow the functional tests section for basic verification
3. Run integration tests for complex scenarios
4. Check performance tests for load handling

**Test coverage includes:**
- ✅ 5 Functional tests (GET, POST, statistics, filtering)
- ✅ 3 Integration tests (sequential requests, port switching)
- ✅ 2 Performance tests (load handling, memory)
- ✅ 3 Error handling tests (invalid input, network issues)
- ✅ 2 UI tests (real-time updates, scrolling)

**Estimated testing time:** 30-45 minutes

---

## Console Test Results
The application has been tested with:
- 3 concurrent requests (1 GET, 2 POST)
- Accurate request counting and statistics
- Correct JSON serialization/deserialization
- Proper filtering and log display

### Sample Test Output
```
Starting HTTP Server Test...
Server started on port 5000
Server is ready

--- Test 1: GET Request ---
Response: {"status":"Running","getRequests":0,"postRequests":0,"avgTimeMs":0}

--- Test 2: POST Request ---
Response: {"id":"68fc1f97-8af0-4776-be5e-a423e20221a5"}

--- Server Statistics ---
Total Requests: 3
GET Requests: 1
POST Requests: 2
Average Response Time: 18.67 ms
Success (2xx): 3
```

---

## Requirements Met

✅ HTTP Server with GET/POST support  
✅ Configurable port  
✅ HTTP Client for requests  
✅ JSON payload handling  
✅ Real-time monitoring and statistics  
✅ Logging to file and UI  
✅ Request filtering by type and status  
✅ Peak load tracking (requests per minute)  
✅ Multi-threaded request processing  
✅ Graceful server control  
✅ Enhanced user interface with color coding  
✅ Comprehensive testing documentation  

---

## Future Enhancements
- WebSocket support for real-time updates
- GraphQL query support
- Request/response body beautification
- Rate limiting and throttling
- Database persistence
- Performance metrics dashboard
- Drag-and-drop file upload for JSON
- Keyboard shortcuts
- Dark mode support
