using CleanSync.Booking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CleanSync.Booking.Infrastructure.Data.Configurations
{
    public class BookingConfiguration : IEntityTypeConfiguration<Domain.Entities.Booking>
    {
        public void Configure(EntityTypeBuilder<Domain.Entities.Booking> builder)
        {
            builder.HasKey(b => b.Id);

            builder.Property(b => b.ServiceId).IsRequired();
            builder.Property(b => b.ScheduleId).IsRequired();

            builder.OwnsOne(b => b.TotalPrice, money =>
            {
                money.Property(m => m.Amount)
                     .HasColumnName("TotalPriceAmount")
                     .HasColumnType("decimal(18,2)")
                     .IsRequired();

                money.Property(m => m.Currency)
                     .HasColumnName("TotalPriceCurrency")
                     .HasMaxLength(3)
                     .IsRequired();
            });

            builder.HasOne<Service>()
                   .WithMany()
                   .HasForeignKey(b => b.ServiceId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}