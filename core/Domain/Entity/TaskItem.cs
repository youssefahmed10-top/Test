using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entity
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string? Titel { get; set; } = string.Empty;
        public bool IsCompleted { get; set; } = false;

    }
}
