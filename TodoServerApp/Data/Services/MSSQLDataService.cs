using Microsoft.EntityFrameworkCore;
using TodoServerApp.Data.Interfaces;

namespace TodoServerApp.Data.Services
{
    public class MSSQLDataService(ApplicationDbContext context) : IDataService
    {
        public async Task<IEnumerable<TaskItem>> GetAllAsync()
        {
            return await context.TaskItems.ToArrayAsync();
            
        }

        public async Task SaveAsync(TaskItem taskitem)
        {
            if (taskitem.Id == 0)
            {
                taskitem.CreatedDate = DateTime.Now;
                await context.TaskItems.AddAsync(taskitem);
            }
            else
            {
                context.TaskItems.Update(taskitem);
            }
            await context.SaveChangesAsync();
        }

        public async Task<TaskItem> GetTaskAsync(int Id)
        {
            return await context.TaskItems.FirstAsync(x => x.Id == Id);
        }

        public async Task DeleteAsync(int Id)
        {
            var taskItem = await context.TaskItems.FirstAsync(x => x.Id == Id);
            context.TaskItems.Remove(taskItem);
            await context.SaveChangesAsync();
        }
    }
}
