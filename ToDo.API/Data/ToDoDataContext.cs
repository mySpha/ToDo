using Microsoft.EntityFrameworkCore;

namespace ToDo.API.Data
{
    public class ToDoDataContext : DbContext
    {
        public ToDoDataContext(DbContextOptions<ToDoDataContext> options): base(options)
        {
            
        }

        public DbSet<ToDoActivity> Items { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Status> Statuses { get; set; }
    }
}
