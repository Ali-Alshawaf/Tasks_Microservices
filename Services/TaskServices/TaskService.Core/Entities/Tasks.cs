using System;
using System.Collections.Generic;
using System.Text;

namespace TaskService.Core.Entities
{
    public class Tasks
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public DateTime DueDate { get; set; }
        public bool IsCompleted { get; set; }
        public bool IsDeleted { get; set; }

    }
}
