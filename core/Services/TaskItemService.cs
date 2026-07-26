using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Contract;
using Domain.Entity;
using ServicesAbstraction.Contract;
using Shared.Dtos;

namespace Services
{
    public class TaskItemService(ITaskItemRepository _taskItemRepository) : ITaskItemService
    {
        public async Task CreateTaskAsync(TaskRequestDto taskRequestDto)
        {
            var Task = new TaskItem
            {
                Titel = taskRequestDto.Titel,
                IsCompleted = false
            };

            await _taskItemRepository.CreateTaskAsync(Task);

        }

        public async Task<IEnumerable<TaskResponceDto>> GetAllAsync()
        {
            var GetDataTask =await _taskItemRepository.GetTaskAsync();

            return GetDataTask.Select(t => new TaskResponceDto 
            {
                Id = t.Id,
                Titel = t.Titel,
                IsCompleted = t.IsCompleted,
            });
    
        }
    }
}
