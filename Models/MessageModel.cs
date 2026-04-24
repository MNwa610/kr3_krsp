using System;

namespace HttpMonitoringSystem.Models;

public class MessageModel
{
    public Guid Id { get; set; }
    public string Message { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}