using Models;
namespace Services;
public interface IFamilyService
{
    Task<FamilyTree?> GetTreeAsync(int treeId);
    Task<FamilyMember> AddMemberAsync(int treeId, FamilyMember member);
    Task DeleteMemberAsync(int memberId, int performedByUserId);
    Task<UpdateRequest> CreateUpdateRequestAsync(UpdateRequest req);
    Task<IEnumerable<UpdateRequest>> GetPendingRequestsAsync();
    Task ApproveRequestAsync(int requestId, int approverUserId);
}
