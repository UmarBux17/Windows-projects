using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Agri_Connect.Models;

namespace Agri_Connect.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Agri_Connect.Models.ForumPost> ForumPost { get; set; } = default!;
        public DbSet<Agri_Connect.Models.Product> Product { get; set; } = default!;
        public DbSet<Agri_Connect.Models.Project> Project { get; set; } = default!;
    }
}
