using DataAccess.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Data;

public class ApplicationDbContext : IdentityDbContext<User, IdentityRole<int>, int>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // Users вже є в IdentityDbContext, не потрібно додавати
    public DbSet<Town> Towns { get; set; } = null!;
    public DbSet<Cell> Cells { get; set; } = null!;
    public DbSet<Building> Buildings { get; set; } = null!;
    
    // Game system
    public DbSet<Game> Games { get; set; } = null!;
    public DbSet<GameEvent> GameEvents { get; set; } = null!;
    
    // Progression
    public DbSet<Technology> Technologies { get; set; } = null!;
    public DbSet<UserTechnology> UserTechnologies { get; set; } = null!;
    public DbSet<Quest> Quests { get; set; } = null!;
    public DbSet<UserQuest> UserQuests { get; set; } = null!;
    public DbSet<Achievement> Achievements { get; set; } = null!;
    public DbSet<UserAchievement> UserAchievements { get; set; } = null!;
    
    // Resources
    public DbSet<ResourceType> ResourceTypes { get; set; } = null!;
    public DbSet<ResourceTransaction> ResourceTransactions { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration - додаткові налаштування до Identity
        modelBuilder.Entity<User>(entity =>
        {
            // Identity вже налаштовує Id, UserName, Email
            // Додаємо тільки додаткові властивості
        });

        // Town configuration
        modelBuilder.Entity<Town>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.HasOne(e => e.User)
                  .WithMany(u => u.Towns)
                  .HasForeignKey(e => e.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Cell configuration (5x5 grid)
        modelBuilder.Entity<Cell>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Town)
                  .WithMany(t => t.Cells)
                  .HasForeignKey(e => e.TownId)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Building)
                  .WithMany()
                  .HasForeignKey(e => e.BuildingId)
                  .OnDelete(DeleteBehavior.SetNull);
            // Унікальна комбінація координат в межах міста
            entity.HasIndex(e => new { e.TownId, e.X, e.Y }).IsUnique();
        });

        // Building configuration
        modelBuilder.Entity<Building>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
        });

        // Game configuration
        modelBuilder.Entity<Game>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
        });

        // GameEvent configuration
        modelBuilder.Entity<GameEvent>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Game)
                  .WithMany(g => g.Events)
                  .HasForeignKey(e => e.GameId)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.User)
                  .WithMany()
                  .HasForeignKey(e => e.UserId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        // Technology configuration
        modelBuilder.Entity<Technology>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.HasOne(e => e.PrerequisiteTech)
                  .WithMany()
                  .HasForeignKey(e => e.PrerequisiteTechId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // UserTechnology configuration
        modelBuilder.Entity<UserTechnology>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.User)
                  .WithMany(u => u.Technologies)
                  .HasForeignKey(e => e.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Technology)
                  .WithMany()
                  .HasForeignKey(e => e.TechnologyId)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.UserId, e.TechnologyId }).IsUnique();
        });

        // Quest configuration
        modelBuilder.Entity<Quest>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
        });

        // UserQuest configuration
        modelBuilder.Entity<UserQuest>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.User)
                  .WithMany(u => u.Quests)
                  .HasForeignKey(e => e.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Quest)
                  .WithMany()
                  .HasForeignKey(e => e.QuestId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Achievement configuration
        modelBuilder.Entity<Achievement>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
        });

        // UserAchievement configuration
        modelBuilder.Entity<UserAchievement>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.User)
                  .WithMany(u => u.Achievements)
                  .HasForeignKey(e => e.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Achievement)
                  .WithMany()
                  .HasForeignKey(e => e.AchievementId)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.UserId, e.AchievementId }).IsUnique();
        });

        // ResourceTransaction configuration
        modelBuilder.Entity<ResourceTransaction>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.User)
                  .WithMany(u => u.Transactions)
                  .HasForeignKey(e => e.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
