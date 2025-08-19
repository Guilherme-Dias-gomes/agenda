using agenda.Models;
using Microsoft.EntityFrameworkCore;

namespace agenda.Data
{
    public class AppDbContext : DbContext
    {

        
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)   
        {

        }

        public DbSet<AgendaModel> Agendas { get; set; }

    }
}
