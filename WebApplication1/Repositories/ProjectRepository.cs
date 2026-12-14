using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Repositories
{
    public class ProjectRepository
    {
        public readonly ApplicationContext _dbContext;

        public ProjectRepository(ApplicationContext dbcontext)
        {
            _dbContext = dbcontext;
        }

        public async Task AddProjectAsync(newProject newProject)
        {
            await _dbContext.Projects.AddAsync(newProject);
            await _dbContext.SaveChangesAsync();
        }

        //p.UserId == UserId: hỏi “project này của ai?
        public Task<List<newProject>> GetAllProjectAsync(int userId)
        {
            return _dbContext.Projects.Include(p => p.User).Where(p => p.UserId == userId || p.ProjectMembers
                .Any(member => member.UserId == userId))
                .ToListAsync();
        }

        public async Task UpdateProjectAsync(newProject newProject)
        {
            _dbContext.Projects.Update(newProject);
            await _dbContext.SaveChangesAsync();
        }

        //p.Id == id: có nghĩa là đây là project số mấy
        public async Task<newProject?> GetProjectByIdAsync(int id)
        {
            return await _dbContext.Projects.FirstOrDefaultAsync(p => p.Id == id);
        }


        public async Task DeleteProjectAsync(newProject project)
        {
            project.DelFlag = true;
            await _dbContext.SaveChangesAsync();
        }

        public Task<bool> CanAccessProjectAsync(int projectId, int userId)
        {
            return _dbContext.Projects.AnyAsync(project =>
                project.Id == projectId &&
                (project.UserId == userId ||
                 project.ProjectMembers.Any(member => member.UserId == userId)));
        }


        public async Task<List<AddStatusTask>> GetStatusTasksByProjectIdAsync(int projectId)
        {
            return await _dbContext.AddStatusTasks  // truy cập bảng
                .Where(s => s.ProjectId == projectId) //lọc trạng thái có projectId nào
                .OrderBy(s => s.Position)//sắp xếp theo thứ tự tăng dần
                .ToListAsync();
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _dbContext.SaveChangesAsync();
        }

        //Kiểm
        //  tra role người dùng
        public async Task<string?> GetUserRoleAsync(int projectId, int userId)
        {
            var project = await _dbContext.Projects
            .Where(project => project.Id == projectId)
            .Select(project => new
            {
                project.UserId // mỗi dự án lấy ra 1 chủ dự an
            }).FirstOrDefaultAsync();

            if (project == null)
            {
                return null;
            }

            if (project.UserId == userId)
            {
                return "Owner";
            }

            return await _dbContext.ProjectMembers
                .Where(member => member.ProjectId == projectId && member.UserId == userId)
                .Select(member => member.Role).FirstOrDefaultAsync();
        }

    }
}
