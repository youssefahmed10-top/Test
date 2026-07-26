using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entity;

namespace Domain.Contract
{
    public interface ITaskItemRepository
    {
        Task<IEnumerable<TaskItem>> GetTaskAsync(bool AsNoTracking = false);
        Task CreateTaskAsync(TaskItem taskItem );
    }
}
