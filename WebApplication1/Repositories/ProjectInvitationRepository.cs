
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Repositories
{
    public class ProjectInvitationRepository
    {
        public readonly ApplicationContext _dbContext;

        public ProjectInvitationRepository(ApplicationContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ProjectInvitation> AddMember(ProjectInvitation projectInvitation)
        {
            await _dbContext.ProjectInvitations.AddAsync(projectInvitation);
            await _dbContext.SaveChangesAsync();
            return projectInvitation;
        }

        public async Task<List<ProjectInvitation>> GetInvitationsByUserIdAsync(int userId)
        {
            return await _dbContext.ProjectInvitations
            .Include(x=>x.Project)
            .Include(x => x.InvitedUser)
            .Include(x=>x.InvitedByUser)
            .Where(x => x.InvitedUserId == userId && x.Status == "Pending")
            .OrderByDescending(x => x.Id) //Sắp xếp kết quả theo Id giảm dần
            .ToListAsync();
        }

        public async Task<ProjectInvitation?> GetIdByAsync(int invitationId)
        {
            return await _dbContext.ProjectInvitations
            .FirstOrDefaultAsync(b => b.Id == invitationId); //Tìm bản ghi đầu tiên thỏa mãn điều kiện
        }

        public async Task UpdateAcceptInvitationAsync(ProjectInvitation invitation)
        {
            _dbContext.ProjectInvitations.Update(invitation);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<bool> HasPendingInvitationAsync(int projectId, int userId)
        {
            return await _dbContext.ProjectInvitations.AnyAsync(i =>
            i.ProjectId == projectId &&
            i.InvitedUserId == userId &&
            i.Status == "Pending");
        }
    }
}
