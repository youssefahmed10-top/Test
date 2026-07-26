using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared.Dtos;

namespace ServicesAbstraction.Contract
{
    public interface ITaskItemService
    {
        Task <IEnumerable<TaskResponceDto>> GetAllAsync();
        Task CreateTaskAsync(TaskRequestDto taskRequestDto);

    }
}
