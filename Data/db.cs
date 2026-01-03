using BackendEjercicio2.Models.Entities;
using Microsoft.EntityFrameworkCore;
namespace BackendEjercicio2.Data
{
    public class db : DbContext
    {
        public db(DbContextOptions<db> options)
            : base(options)
        {
        }

        public DbSet<Provider> Providers { get; set; }
    }
}
