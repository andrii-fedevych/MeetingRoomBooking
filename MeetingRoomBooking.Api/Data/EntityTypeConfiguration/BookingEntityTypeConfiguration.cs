using MeetingRoomBooking.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MeetingRoomBooking.Api.Data.EntityTypeConfiguration;

public class BookingEntityTypeConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.HasKey(b => b.Id);
        
        builder.Property(b => b.Title)
            .IsRequired()
            .HasMaxLength(200);
        
        builder.Property(b => b.StartUtc).IsRequired();
        
        builder.Property(b => b.EndUtc).IsRequired();
        
        builder.HasOne(b => b.Room)
            .WithMany(b => b.Bookings)
            .HasForeignKey(b => b.RoomId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasIndex(b => new {b.RoomId, b.StartUtc, b.EndUtc});
        
        builder.HasOne(b => b.Room)
            .WithMany(b => b.Bookings)
            .HasForeignKey(b => b.RoomId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}