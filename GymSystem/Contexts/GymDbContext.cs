using GymSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace GymSystem.Contexts
{
    public class GymDbContext : DbContext
    {

        public GymDbContext(DbContextOptions options):base(options)
        {
            
        }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer("server=.;DataBase=GymSystem;Trusted_Connection=true;TrustServerCertificate=true");
        //}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        #region DbSets
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Plan> Plans { get; set; }
        public DbSet<Membership> Memeberships { get; set; }
        public DbSet<Session> Sessions { get; set; }
        #endregion
    }
}
