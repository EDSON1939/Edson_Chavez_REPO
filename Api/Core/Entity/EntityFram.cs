using Core.Model;
using Microsoft.EntityFrameworkCore;

public class BancoDbContext : DbContext
{
    public BancoDbContext(DbContextOptions<BancoDbContext> options) : base(options) { }

    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Payment>(e =>
        {
            e.ToTable("payments");
            e.HasKey(x => x.payment_id);
            e.Property(x => x.service_provider).IsRequired().HasMaxLength(200);
            e.Property(x => x.amount).HasColumnType("numeric(12,2)");
            e.Property(x => x.currency).IsRequired().HasMaxLength(3);
            e.Property(x => x.status).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.created_at)
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("now()");
            e.HasIndex(x => new { x.customer_id, x.created_at }).HasDatabaseName("idx_payments_customer_created_at");
        });
    }
}
