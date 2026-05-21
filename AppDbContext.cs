using Microsoft.EntityFrameworkCore;

namespace Todo
{
    public class AppDbContext : DbContext
    {
        public DbSet<Todo> Todos { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // ĐÃ SỬA: Thay dấu chấm "." bằng tên SQL Server chính xác của máy bạn
            string connectionString = @"Server=DESKTOP-B9IAKT2;Database=TodoDb;Trusted_Connection=True;TrustServerCertificate=True;";

            optionsBuilder.UseSqlServer(connectionString);
        }
    }
}