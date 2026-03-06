using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using HorizonFutureVest.Domain.Entities;
using HorizonFutureVest.Persistence;


namespace HorizonFutureVest.Persistence
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Country> Countries => Set<Country>();
        public DbSet<MacroIndicator> MacroIndicators => Set<MacroIndicator>();
        public DbSet<CountryIndicator> CountryIndicators => Set<CountryIndicator>();
        public DbSet<ReturnRateConfig> ReturnRateConfigs => Set<ReturnRateConfig>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Country>()
                .HasIndex(c => c.IsoCode)
                .IsUnique();

            modelBuilder.Entity<CountryIndicator>()
                .HasIndex(ci => new { ci.CountryId, ci.MacroIndicatorId, ci.Year })
                .IsUnique(); // evita repetidos por país+indicador+year

            modelBuilder.Entity<MacroIndicator>()
    .Property(m => m.MinExpected)
    .HasPrecision(18, 6);

            modelBuilder.Entity<MacroIndicator>()
                .Property(m => m.MaxExpected)
                .HasPrecision(18, 6);


            // Configura decimal precision si deseas
            modelBuilder.Entity<MacroIndicator>().Property(m => m.Weight).HasPrecision(18, 6);
            modelBuilder.Entity<CountryIndicator>().Property(c => c.Value).HasPrecision(18, 6);
            modelBuilder.Entity<ReturnRateConfig>().Property(r => r.MinRate).HasPrecision(18, 6);
            modelBuilder.Entity<ReturnRateConfig>().Property(r => r.MaxRate).HasPrecision(18, 6);

        }
    }
}
