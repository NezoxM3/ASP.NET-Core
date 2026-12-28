using MessagesApi.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace MessagesApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        if (Database.GetDbConnection() is SqliteConnection sqlite)
        {
            sqlite.CreateFunction(
                "lower_uk",
                (string? value) => value?.ToLowerInvariant(),
                isDeterministic: true);
        }
    }

    public DbSet<Sender> Senders => Set<Sender>();

    public DbSet<AuthToken> Tokens => Set<AuthToken>();

    public DbSet<Category> Categories => Set<Category>();

    [DbFunction("lower_uk", IsBuiltIn = true)]
    public static string LowerUk(string value) => throw new NotSupportedException();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Sender>(e =>
        {
            e.HasKey(s => s.Email);
            e.Property(s => s.Email).HasMaxLength(256);
        });

        modelBuilder.Entity<AuthToken>(e =>
        {
            e.Property(t => t.Token).HasMaxLength(100);
            e.Property(t => t.Email).HasMaxLength(256);
            e.HasIndex(t => t.Token).IsUnique();
            e.HasOne<Sender>().WithMany().HasForeignKey(t => t.Email);
        });

        var utc = new ValueConverter<DateTime, DateTime>(
            v => v,
            v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

        modelBuilder.Entity<Category>(e =>
        {
            e.Property(c => c.Name).IsRequired().HasMaxLength(100);
            e.Property(c => c.ImagePath).HasMaxLength(300);
            e.Property(c => c.CreatedAt).HasConversion(utc);
            e.Property(c => c.UpdatedAt).HasConversion(utc);
        });
    }
}
