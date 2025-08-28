using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BlogPost.Models
{
    public class AppDbContext(IConfiguration configuration) : IdentityDbContext<AppUser>
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            optionsBuilder.UseMySql(
                connectionString,
                ServerVersion.AutoDetect(connectionString) // automatically detects MySQL version
            );
        }

        public DbSet<CategoryEntity> Categories {get;set;}
        public DbSet<TagEntity> Tags {get;set;}
        public DbSet<PostEntity> Posts {get;set;}
    }
}
