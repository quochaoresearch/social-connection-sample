using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<DiscordUser> DiscordUsers => Set<DiscordUser>();
    public DbSet<TelegramUser> TelegramUsers => Set<TelegramUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DiscordUser>(entity =>
        {
            entity.ToTable("discord_users");
            entity.HasIndex(e => e.DiscordId).IsUnique();
        });

        modelBuilder.Entity<TelegramUser>(entity =>
        {
            entity.ToTable("telegram_users");
            entity.HasIndex(e => e.TelegramId).IsUnique();
        });
    }
}
