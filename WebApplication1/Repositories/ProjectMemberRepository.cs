using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration.UserSecrets;
using WebApplication1.Data;
using WebApplication1.DTOs.Member;
using WebApplication1.Models;

namespace WebApplication1.Repositories
{
    public class ProjectMemberRepository
    {
        private readonly ApplicationContext _dbContext;

        public ProjectMemberRepository(ApplicationContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Task<User?> GetUserByEmailAsync(string email)
        {
            return _dbContext.Users.FirstOrDefaultAsync(u => u.Email.Trim().ToLower() == email);
        }

        public async Task<List<GetMemberResponseDTo>> GetProjectUsersAsync(int projectId)
        {
            var owners = await _dbContext.Projects
            .Where(p => p.Id == projectId && p.User != null)
            .Select(p => new GetMemberResponseDTo
            {
                Id = p.User!.Id,
                Email = p.User.Email,
                Role = "Owner"
            }).ToListAsync();
            var members = await _dbContext.ProjectMembers
            .Where(x => x.ProjectId == projectId && x.User != null && !x.DelFlag)
            .Select(pm => new GetMemberResponseDTo
            {
                Id = pm.User.Id,
                Email = pm.User.Email,
                Role = pm.Role,
                CreateAt = pm.CreatedAt,
                UpdateAt = pm.UpdatedAt
            }).ToListAsync();
            return owners.Concat(members).DistinctBy(u => u.Id).ToList(); //DistinctBy loại bỏ trùng theo Id (phòng trường hợp chủ project cũng nằm trong bảng thành viên).
        }

        public Task<bool> IsMemberAsync(int projectId, int userId)
        {
            return _dbContext.ProjectMembers.AnyAsync(member => member.ProjectId == projectId && member.UserId == userId && !member.DelFlag);
        }

        public async Task<ProjectManger> AddMemberAsync(ProjectManger member)
        {
            await _dbContext.ProjectMembers.AddAsync(member);
            await _dbContext.SaveChangesAsync();
            return member;
        }

        public async Task<ProjectManger?> GetMemberByIdAsync(int projectId, int userId)
        {
            return await _dbContext.ProjectMembers.FirstOrDefaultAsync(p => p.ProjectId == projectId && p.UserId == userId && !p.DelFlag);
        }

        public async Task UpdateMemberAsync(ProjectManger member)
        {
            _dbContext.ProjectMembers.Update(member);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteMemberAsync(ProjectManger member)
        {
            member.DelFlag = true;
            await _dbContext.SaveChangesAsync();
        }
    }
}
