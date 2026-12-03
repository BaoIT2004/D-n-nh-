

using System.Text;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;


namespace WebApplication1.Repositories
{
    public class TaskItemRepositories
    {
        private readonly ApplicationContext _dbcontext;

        public TaskItemRepositories(
            ApplicationContext dbcontext
        )
        {
            _dbcontext = dbcontext;
        }

        public async Task AddTaskItem(TaskItem taskItem)
        {
            try
            {
                await _dbcontext.TaskItem.AddAsync(taskItem);
                await _dbcontext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi: ", ex);
            }
        }

        public async Task<List<TaskItem>> GetAllTaskItemAsync(int statusId)
        {
            return await _dbcontext.TaskItem
            .Include(task => task.Status)
            .Where(task => task.StatusId == statusId && task.ParentId == null) //ParentId == null là điều kiện lọc task gốc. Trong DB, task gốc không có cha nên cột ParentId để null; subtask thì ParentId mang Id của cha.
            .OrderBy(task => task.Position)
            .ToListAsync();
        }

        public async Task UpdateTaskItemAsync(TaskItem taskItem)
        {
            _dbcontext.TaskItem.Update(taskItem);
            await _dbcontext.SaveChangesAsync();
        }

        // Include(p => p.Status): lấy thông tin Status.
        // ThenInclude(status => status!.Project): lấy tiếp Project thuộc Status.
        // Include(p => p.CreatedByUser): lấy người tạo Task.
        public async Task<TaskItem?> GetStatusItemAsync(int taskItemId)
        {
            return await _dbcontext.TaskItem
                .Include(p => p.Status)
                .ThenInclude(status => status!.Project)
                .Include(p => p.CreatedByUser)
                .Include(p => p.Assignee)
                .Include(p => p.SubTasks)
                .ThenInclude(s => s.Status)
                .Include(p => p.SubTasks)
                .ThenInclude(s => s.Assignee)
                .FirstOrDefaultAsync(p => p.Id == taskItemId);
        }

        // lấy toàn bộ task con


        public async Task<List<TaskItem>> GetDescendantTaskItemsAsync(int rootTaskItemId)
        {
            var result = new List<TaskItem>();  // tạo danh sách kết quả
            var visited = new HashSet<int> { rootTaskItemId };
            var parentIds = new List<int> { rootTaskItemId }; //Lưu ID Task cha ban đầu

            while (parentIds.Count > 0)
            {
                var children = await _dbcontext.TaskItem.Where(t => t.ParentId.HasValue && //Kiểm tra Task có ID cha hay không
                parentIds.Contains(t.ParentId.Value))//Kiểm tra ID cha của Task có nằm trong danh sách parentIds không.
                .ToListAsync(); //Thực hiện truy vấn Database và lấy danh sách Task tìm được.

                var nextLevel = children
                .Where(task => visited.Add(task.Id))
                .ToList();

                if (nextLevel.Count == 0) //Kiểm tra không còn Task con
                {
                    break;
                }

                result.AddRange(nextLevel); //Thêm Task con vào kết quả
                parentIds = nextLevel.Select(t => t.Id).ToList(); //Cập nhật danh sách ID cha
            }
            return result;
        }



        public async Task<TaskItem?> GetTaskItemByStatusIdAsync(int statusId)
        {
            return await _dbcontext.TaskItem.FirstOrDefaultAsync(p => p.StatusId == statusId);
        }
        public async Task DeleteTaskItemReposity(List<TaskItem> taskItems)
        {
            for (int i = 0; i < taskItems.Count; i++)
            {
                taskItems[i].DelFlag = true;
            }
            await _dbcontext.SaveChangesAsync();
        }

        public Task<TaskItem?> GetTaskItemAsync(int taskItemId)
        {
            return _dbcontext.TaskItem.Include(t => t.Status).FirstOrDefaultAsync(task => task.Id == taskItemId);
        }

        public async Task<List<TaskItem>> GetTaskItemsByProjectIdAsync(int projectId)
        {
            return await _dbcontext.TaskItem
            .Include(t => t.Status).Where(t => t.Status!.ProjectId == projectId).ToListAsync();
        }

        public async Task<List<TaskItem>> GetTasksForReorderAsync(int statusId)
        {
            return await _dbcontext.TaskItem
            .Where(t => t.StatusId == statusId && t.ParentId == null && !t.DelFlag) // lấy những task thuộc statusId lấy task chính và delfalg = false
            .OrderBy(t => t.Position) // sắp xếp task theo danh sách tăng dần từ nhỏ đến lớn
            .ToListAsync();
        }

        public async Task SaveChangeAsync()
        {
            await _dbcontext.SaveChangesAsync();
        }
    }
}
