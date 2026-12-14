using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Repositories
{
    public class TaskAttachmentRepository
    {
        public readonly ApplicationContext _dbContext;

        public TaskAttachmentRepository(ApplicationContext dbcontext)
        {
            _dbContext = dbcontext;
        }

        //hàm lấy attachment
        public Task<TaskAttachment?> GetAttachmentAsync(int attachmentId)
        {
            return _dbContext.TaskAttachments.FirstOrDefaultAsync(a =>
                a.Id == attachmentId && !a.DelFlag);
        }

        public Task<List<TaskAttachment>> GetTaskAttachmentsAsync(int taskItemId)
        {
            return _dbContext.TaskAttachments
                .Where(a => a.TaskItemId == taskItemId && !a.DelFlag)
                .OrderByDescending(a => a.UploadedAt)
                .ToListAsync();
        }

        public Task<List<TaskAttachment>> GetAttachmentsByTaskItemIdsAsync(IEnumerable<int> taskItemId)  //  nhận danh sách Id
        {

            var ids = taskItemId.ToList(); // loại bỏ Id bị trùng chuyển thành
            return _dbContext.TaskAttachments
                .Where(attachment => ids.Contains(attachment.TaskItemId) && !attachment.DelFlag)
                .ToListAsync();
        }

        // 1. Thêm
        public async Task AddTaskAttachmentAsync(TaskAttachment attachment)
        {
            await _dbContext.TaskAttachments.AddAsync(attachment);
            await _dbContext.SaveChangesAsync();
        }

        // 2.Xóa
        public async Task DeleteAttachmentAsync(TaskAttachment taskAttachment)
        {
            taskAttachment.DelFlag = true;
            await _dbContext.SaveChangesAsync();
        }

        public async Task SoftDeleteAttachmentsByTaskItemIdsAsync(IEnumerable<int> taskItemIds)
        {
            var ids = taskItemIds.ToList();
            var attachments = await _dbContext.TaskAttachments
                .Where(attachment => ids.Contains(attachment.TaskItemId) && !attachment.DelFlag)
                .ToListAsync();

            foreach (var attachment in attachments)
            {
                attachment.DelFlag = true;
            }
        }

        public Task<TaskItem?> GetTaskItemByIdAsync(int taskItemId)
        {
            return _dbContext.TaskItem.Include(t => t.Status).FirstOrDefaultAsync(task => task.Id == taskItemId);
        }

    }
}
