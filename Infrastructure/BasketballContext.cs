using Microsoft.EntityFrameworkCore;
using Domain;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure
{
    public class BasketballContext : IdentityDbContext<User>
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
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>().Property(u => u.FirstName).IsRequired().HasMaxLength(50);
            modelBuilder.Entity<User>().Property(u => u.LastName).IsRequired().HasMaxLength(50);
            modelBuilder.Entity<User>().Property(u => u.Email).IsRequired();
            modelBuilder.Entity<User>().HasIndex(u => u.NormalizedEmail).IsUnique();
            modelBuilder.Entity<User>().Property(u => u.NormalizedEmail).IsRequired();

            modelBuilder.Entity<IdentityUserRole<string>>().HasIndex(ur => ur.UserId).IsUnique();

            modelBuilder.Entity<Arena>().Property(a => a.Name).IsRequired().HasMaxLength(50);
            modelBuilder.Entity<Arena>().Property(a => a.Country).IsRequired().HasMaxLength(50);
            modelBuilder.Entity<Arena>().Property(a => a.City).IsRequired().HasMaxLength(50);
            modelBuilder.Entity<Arena>().ToTable(t => t.HasCheckConstraint("CK_Arena_Capacity", "Capacity > 0"));
            modelBuilder.Entity<Arena>().HasIndex(a => a.Name).IsUnique();

            modelBuilder.Entity<Club>().Property(c => c.Name).IsRequired().HasMaxLength(50);
            modelBuilder.Entity<Club>().Property(c => c.Country).IsRequired().HasMaxLength(50);
            modelBuilder.Entity<Club>().Property(c => c.City).IsRequired().HasMaxLength(50);
            modelBuilder.Entity<Club>().HasIndex(c => c.Name).IsUnique();


            modelBuilder.Entity<Game>().HasOne(g => g.HomeClub).WithMany(c => c.HomeGames).HasForeignKey(g => g.HomeClubId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Game>().HasOne(g => g.AwayClub).WithMany(c => c.AwayGames).HasForeignKey(g => g.AwayClubId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Game>().HasOne(g => g.Arena).WithMany(a => a.Games).HasForeignKey(g => g.ArenaId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Game>().HasOne(g => g.Season).WithMany(s => s.Games).HasForeignKey(g => g.SeasonId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Game>().ToTable(t => t.HasCheckConstraint("CK_Game_Values",
                  "HomeClubScore >= 0 AND AwayClubScore >=0 AND HomeClubScore<>AwayClubScore AND HomeClubId<>AwayClubId AND Attendance>=0"
              ));

            modelBuilder.Entity<League>().Property(l => l.Name).IsRequired().HasMaxLength(50);
            modelBuilder.Entity<League>().Property(l => l.Region).IsRequired().HasMaxLength(50);
            modelBuilder.Entity<League>().ToTable(t => t.HasCheckConstraint("CK_League_MaxNumberOfClubs", "MaxNumberOfClubs >= 2"));
            modelBuilder.Entity<League>().HasIndex(l => l.Name).IsUnique();

            modelBuilder.Entity<Participation>().HasKey(p => new { p.SeasonId, p.ClubId });
            modelBuilder.Entity<Participation>().ToTable(t => t.HasCheckConstraint("CK_Participation_Values", "Wins>=0 AND Losses>=0"));

            modelBuilder.Entity<Season>().HasOne(s => s.League).WithMany(l => l.Seasons).HasForeignKey(s => s.LeagueId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Season>().HasIndex(s => new { s.LeagueId, s.Period }).IsUnique();
            modelBuilder.Entity<Season>().ToTable(t => t.HasCheckConstraint(
                "CK_Season_Period",
                "LEN(Period) = 9 AND Period LIKE '[0-9][0-9][0-9][0-9]/[0-9][0-9][0-9][0-9]'"));
            modelBuilder.Entity<Season>().Property(s => s.Period).IsRequired().HasMaxLength(9);

            BasketballSeeder.Seed(modelBuilder);
        }
    }
}
