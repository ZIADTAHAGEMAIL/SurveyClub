
using Microsoft.EntityFrameworkCore;

namespace SurveyClub.Models

{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
        {
        }
        public DbSet<Polls> Polls { get; set; }
       
    
    
    }
}
