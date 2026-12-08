using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TaskService.Core.Entities;

namespace TaskService.Infrastructure.Data
{
    public class TaskDbContext: DbContext
    {
        public TaskDbContext(DbContextOptions<TaskDbContext> options): base(options)
        {
        }

        public DbSet<Tasks> Tasks { get; set; } = null!;
    }
}
