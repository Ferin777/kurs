using CurrencyExchange.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace CurrencyExchange.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Currency> Currencies => Set<Currency>();
    public DbSet<ExchangeRate> ExchangeRates => Set<ExchangeRate>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Operation> Operations => Set<Operation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Role>(b =>
        {
            b.ToTable("Roles");
            b.Property(x => x.Name).HasMaxLength(50).IsRequired();
            b.Property(x => x.DisplayName).HasMaxLength(100).IsRequired();
            b.Property(x => x.Description).HasMaxLength(200);
            b.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<User>(b =>
        {
            b.ToTable("Users");
            b.Property(x => x.Login).HasMaxLength(50).IsRequired();
            b.Property(x => x.FullName).HasMaxLength(150).IsRequired();
            b.Property(x => x.PasswordHash).HasMaxLength(256).IsRequired();
            b.Property(x => x.PasswordSalt).HasMaxLength(256).IsRequired();
            b.Property(x => x.OperationLimitByn).HasPrecision(18, 2);
            b.HasIndex(x => x.Login).IsUnique();

            b.HasOne(x => x.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(x => x.RoleId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Currency>(b =>
        {
            b.ToTable("Currencies");
            b.Property(x => x.Code).HasMaxLength(3).IsRequired();
            b.Property(x => x.Name).HasMaxLength(100).IsRequired();
            b.Property(x => x.Symbol).HasMaxLength(8);
            b.Property(x => x.RatePer).HasDefaultValue(1);
            b.Property(x => x.BuyMarginPercent).HasPrecision(8, 4);
            b.Property(x => x.SellMarginPercent).HasPrecision(8, 4);
            b.HasIndex(x => x.Code).IsUnique();
        });

        modelBuilder.Entity<ExchangeRate>(b =>
        {
            b.ToTable("ExchangeRates");
            b.Property(x => x.NbrbRate).HasPrecision(18, 6);
            b.Property(x => x.BuyRate).HasPrecision(18, 4);
            b.Property(x => x.SellRate).HasPrecision(18, 4);
            b.Property(x => x.BuyMargin).HasPrecision(5, 4);
            b.Property(x => x.SellMargin).HasPrecision(5, 4);

            b.HasIndex(x => x.CurrencyId).IsUnique();

            b.HasOne(x => x.Currency)
                .WithOne(c => c.Rate)
                .HasForeignKey<ExchangeRate>(x => x.CurrencyId)
                .OnDelete(DeleteBehavior.Cascade);

            b.HasOne(x => x.UpdatedByUser)
                .WithMany()
                .HasForeignKey(x => x.UpdatedByUserId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Client>(b =>
        {
            b.ToTable("Clients");
            b.Property(x => x.FullName).HasMaxLength(200).IsRequired();
            b.Property(x => x.Passport).HasMaxLength(30);
            b.Property(x => x.Phone).HasMaxLength(30);
            b.Property(x => x.Email).HasMaxLength(100);
            b.Property(x => x.IsActive).HasDefaultValue(true);
            b.HasIndex(x => x.FullName);
        });

        modelBuilder.Entity<Operation>(b =>
        {
            b.ToTable("Operations");
            b.Property(x => x.Amount).HasPrecision(18, 4);
            b.Property(x => x.Rate).HasPrecision(18, 4);
            b.Property(x => x.AmountByn).HasPrecision(18, 4);
            b.Property(x => x.Comment).HasMaxLength(500);
            b.Property(x => x.VoidReason).HasMaxLength(500);

            b.HasOne(x => x.Client)
                .WithMany(c => c.Operations)
                .HasForeignKey(x => x.ClientId)
                .OnDelete(DeleteBehavior.SetNull);

            b.HasOne(x => x.Currency)
                .WithMany()
                .HasForeignKey(x => x.CurrencyId)
                .OnDelete(DeleteBehavior.Restrict);

            b.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            b.HasOne(x => x.VoidedByUser)
                .WithMany()
                .HasForeignKey(x => x.VoidedByUserId)
                .OnDelete(DeleteBehavior.SetNull);

            b.HasIndex(x => x.CreatedAt);
            b.HasIndex(x => new { x.CurrencyId, x.CreatedAt });
            b.HasIndex(x => x.IsVoided);
        });
    }
}
