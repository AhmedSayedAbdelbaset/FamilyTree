using System;
namespace Models;
public class AuditLog
{
    public int Id { get; set; }
    public int? UserId { get; set; }
    public string Action { get; set; } = null!;
    public string Entity { get; set; } = null!;
    public string? EntityId { get; set; }
    public string? Changes { get; set; }
    public DateTime CreatedAt { get; set; }
}
