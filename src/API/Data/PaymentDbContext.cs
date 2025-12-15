using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace API.Data;

/// <summary>
/// Database context for the payment gateway system
/// </summary>
public class PaymentDbContext : DbContext
{
    public PaymentDbContext(DbContextOptions<PaymentDbContext> options) 
        : base(options)
    {
    }

    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<WebhookDelivery> WebhookDeliveries { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Transaction entity
        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.HasKey(e => e.TransactionId);
            entity.Property(e => e.TransactionId).IsRequired();
            entity.Property(e => e.CustomerId).IsRequired();
            entity.Property(e => e.Amount).HasColumnType("decimal(18,2)").IsRequired();
            entity.Property(e => e.Currency).HasMaxLength(3).IsRequired();
            entity.Property(e => e.Status).HasConversion<string>().IsRequired();
            entity.Property(e => e.PaymentMethodType).HasConversion<string>().IsRequired();
            entity.Property(e => e.CardLast4).HasMaxLength(4);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.CreatedAt).IsRequired();

            // Indexes for common queries
            entity.HasIndex(e => e.CustomerId);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.CreatedAt);
            entity.HasIndex(e => e.CustomerEmail);
        });

        // Configure WebhookDelivery entity
        modelBuilder.Entity<WebhookDelivery>(entity =>
        {
            entity.HasKey(e => e.DeliveryId);
            entity.Property(e => e.DeliveryId).IsRequired();
            entity.Property(e => e.TransactionId).IsRequired();
            entity.Property(e => e.WebhookUrl).IsRequired();
            entity.Property(e => e.EventType).HasMaxLength(50).IsRequired();
            entity.Property(e => e.PayloadJson).IsRequired();
            entity.Property(e => e.SentAt).IsRequired();

            // Foreign key relationship
            entity.HasOne(e => e.Transaction)
                .WithMany(t => t.WebhookDeliveries)
                .HasForeignKey(e => e.TransactionId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            entity.HasIndex(e => e.TransactionId);
            entity.HasIndex(e => e.EventType);
            entity.HasIndex(e => e.SentAt);
        });
    }
}
