using Microsoft.EntityFrameworkCore;

namespace demoLast.Data
{
    public class Appdbcontex : DbContext
    {
        public Appdbcontex(DbContextOptions<Appdbcontex> options)
        : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
    }
}

