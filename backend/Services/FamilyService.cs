using Microsoft.EntityFrameworkCore;
using Models;
using Infrastructure;
using System.Text.Json;

namespace Services;
public class FamilyService : IFamilyService
{
    private readonly AppDbContext _db;
    private readonly IEmailSender _email;
    public FamilyService(AppDbContext db, IEmailSender email) { _db = db; _email = email; }

    public async Task<FamilyTree?> GetTreeAsync(int treeId)
    {
        return await _db.FamilyTrees.Include(t => t.Members).FirstOrDefaultAsync(t => t.Id == treeId);
    }

    public async Task<FamilyMember> AddMemberAsync(int treeId, FamilyMember member)
    {
        member.FamilyTreeId = treeId;
        member.CreatedAt = DateTime.UtcNow;
        _db.FamilyMembers.Add(member);
        await _db.SaveChangesAsync();
        // audit log omitted for brevity
        return member;
    }

    public async Task DeleteMemberAsync(int memberId, int performedByUserId)
    {
        var m = await _db.FamilyMembers.FindAsync(memberId);
        if (m == null) throw new Exception("Not found");
        _db.FamilyMembers.Remove(m);
        await _db.SaveChangesAsync();
    }

    public async Task<UpdateRequest> CreateUpdateRequestAsync(UpdateRequest req)
    {
        req.CreatedAt = DateTime.UtcNow;
        _db.UpdateRequests.Add(req);
        await _db.SaveChangesAsync();
        // notify supervisors/admins - simplified
        var admins = await _db.Users.Include(u => u.Role).Where(u => u.Role.Name == "Admin" || u.Role.Name == "Supervisor").ToListAsync();
        foreach(var a in admins) {
            await _email.SendEmailAsync(a.Email, "New Update Request", $"A new request (id: {req.Id}) was submitted.");
        }
        return req;
    }

    public async Task<IEnumerable<UpdateRequest>> GetPendingRequestsAsync()
    {
        return await _db.UpdateRequests.Where(r => r.Status == "Pending").ToListAsync();
    }

    public async Task ApproveRequestAsync(int requestId, int approverUserId)
    {
        var req = await _db.UpdateRequests.FindAsync(requestId);
        if (req == null) throw new Exception("Not found");
        req.Status = "Approved";
        req.ReviewedAt = DateTime.UtcNow;
        req.ReviewedByUserId = approverUserId;
        await _db.SaveChangesAsync();
        // apply the payload (simplified): in real app parse payload and update entities
        var members = await _db.Users.ToListAsync();
        // notify family members
        var familyEmails = await _db.Users.Select(u => u.Email).ToListAsync();
        foreach(var e in familyEmails) {
            await _email.SendEmailAsync(e, "Update Approved", $"Request {req.Id} was approved.");
        }
    }
}
