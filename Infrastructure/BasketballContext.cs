using Microsoft.EntityFrameworkCore;
using Domain;

namespace Infrastructure
{
    public class BasketballContext:DbContext
    {
        public DbSet<Arena> Arena { get; set; }
        public DbSet<Club> Club { get; set; }
        public DbSet<Game> Game { get; set; }
        public DbSet<League> League { get; set; }
        public DbSet<Participation> Participation { get; set; }
        public DbSet<Season> Season { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Data Source=(localdb)\MSSQLLocalDB; Initial Catalog=Basketball; Integrated Security=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Game>().HasOne(g => g.HomeClub).WithMany(c => c.HomeGames).HasForeignKey(g => g.HomeClubId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Game>().HasOne(g => g.AwayClub).WithMany(c => c.AwayGames).HasForeignKey(g => g.AwayClubId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Game>().HasOne(g => g.Arena).WithMany(a => a.Games).HasForeignKey(g => g.ArenaId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Game>().HasOne(g => g.Season).WithMany(s => s.Games).HasForeignKey(g => g.SeasonId).OnDelete(DeleteBehavior.Restrict);



            modelBuilder.Entity<Participation>().HasKey(p => new { p.SeasonId, p.ClubId });

            modelBuilder.Entity<Season>().HasOne(s => s.League).WithMany(l => l.Seasons).HasForeignKey(s => s.LeagueId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Season>().HasIndex(s => new { s.LeagueId, s.Period }).IsUnique();
            modelBuilder.Entity<Season>().ToTable(t => t.HasCheckConstraint(
                "CK_Season_Period",
                "LEN(Period) = 9 AND Period LIKE '[0-9][0-9][0-9][0-9]/[0-9][0-9][0-9][0-9]'"));
            modelBuilder.Entity<Season>().Property(s => s.Period).HasMaxLength(9);

            BasketballSeeder.Seed(modelBuilder);
        }
    }
}
