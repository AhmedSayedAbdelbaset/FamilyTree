using System;
using System.Collections.Generic;
namespace Models;
public class FamilyMember
{
    public int Id { get; set; }
    public int FamilyTreeId { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public DateTime? BirthDate { get; set; }
    public int? ParentId { get; set; }
    public string? PhotoUrl { get; set; }
    public int? CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<FamilyMember> Children { get; set; } = new();
}
