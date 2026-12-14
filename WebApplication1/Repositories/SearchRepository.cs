

using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Repositories
{
    public class SearchRepository
    {
        private readonly ApplicationContext _dbContext;

        public SearchRepository(ApplicationContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<newProject>> SearchProjectAsync(string keyWord, int userId)
        {
            var normalizedKeyword = keyWord.Trim().ToLower();

            return await _dbContext.Projects
                .Where(project =>
                    project.nameProject.ToLower().Contains(normalizedKeyword) &&
                    (project.UserId == userId ||
                     project.ProjectMembers.Any(member => member.UserId == userId)))
                .ToListAsync();
        }
    }
}
