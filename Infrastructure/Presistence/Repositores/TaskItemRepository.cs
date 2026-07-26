using Domain.Contract;
using Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Presistence.Data;

namespace Presistence.Repositores
{
    public class TaskItemRepository(TaskDbContext _dbContext) : ITaskItemRepository
    {
        public async Task CreateTaskAsync(TaskItem taskItem)
        {
           await _dbContext.Set<TaskItem>().AddAsync(taskItem);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<TaskItem>> GetTaskAsync(bool asNoTracking = false)
        {
            if (asNoTracking)
            {
                return await _dbContext.Set<TaskItem>()
                                       .AsNoTracking()
                                       .ToListAsync();
            }

            return await _dbContext.Set<TaskItem>()
                                   .ToListAsync();
        }
    }
}
