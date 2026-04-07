using Microsoft.EntityFrameworkCore;
using SalaoApi.Models;

namespace SalaoApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Agendamento> Agendamentos { get; set; }
    }
}

