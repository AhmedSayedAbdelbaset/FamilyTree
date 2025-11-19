using System;
namespace Models;
public class UpdateRequest
{
    public int Id { get; set; }
    public int? FamilyMemberId { get; set; }
    public int FamilyTreeId { get; set; }
    public int RequesterUserId { get; set; }
    public string RequestType { get; set; } = null!; // Create / Update / Delete
    public string Payload { get; set; } = null!; // JSON
    public string Status { get; set; } = "Pending";
    public int? ReviewedByUserId { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public DateTime CreatedAt { get; set; }
}
