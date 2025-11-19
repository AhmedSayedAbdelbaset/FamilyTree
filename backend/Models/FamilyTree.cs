using System;
using System.Collections.Generic;
namespace Models;
public class FamilyTree
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public int? CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<FamilyMember> Members { get; set; } = new();
}
