using Microsoft.EntityFrameworkCore;
using WinITTask.Entity;

namespace WinITTask.Data
{
    public class Appdb : DbContext
    {
        public Appdb(DbContextOptions<Appdb> op) : base(op)
        {
        }
        public DbSet<User> users { get; set; }
        public DbSet<LogCustomerIngestion> logCustomers { get; set; }
        public DbSet<LogItemIngestion> LogItemIngestions { get; set; }
    }
}
