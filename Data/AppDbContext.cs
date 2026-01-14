using Microsoft.EntityFrameworkCore;
using Asandului_Oana_Maria_Lab4master.Models;

namespace Asandului_Oana_Maria_Lab4master.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<PredictionHistory> PredictionHistories { get; set; }
    }
}
