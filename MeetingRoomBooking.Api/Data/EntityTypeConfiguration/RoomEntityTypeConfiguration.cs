using MeetingRoomBooking.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MeetingRoomBooking.Api.Data.EntityTypeConfiguration;

public class RoomEntityTypeConfiguration : IEntityTypeConfiguration<Room>
{
    public void Configure(EntityTypeBuilder<Room> builder)
    {
        builder.HasKey(r => r.Id);
        builder.HasIndex(r => r.Name)
            .IsUnique();
        builder.Property(r => r.Name)
            .IsRequired()
            .HasMaxLength(300);
        builder.Property(r => r.PricePerHour).HasPrecision(18, 2);
        builder.HasData(
            new Room { Id = 1, Name = "Conference Room A", IsPaid = false, PricePerHour = 0m, PriceCurrency = Currency.EUR },
            new Room { Id = 2, Name = "Conference Room B", IsPaid = true, PricePerHour = 20m, PriceCurrency = Currency.EUR }
        );
    }
}
