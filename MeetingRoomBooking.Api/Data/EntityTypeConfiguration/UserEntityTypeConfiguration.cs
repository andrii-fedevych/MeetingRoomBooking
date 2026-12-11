using MeetingRoomBooking.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MeetingRoomBooking.Api.Data.EntityTypeConfiguration;

public class UserEntityTypeConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Email).IsRequired().HasMaxLength(256);
        builder.Property(u => u.Money).IsRequired().HasPrecision(18, 2);
        builder.HasIndex(u => u.Email).IsUnique();

        // Test seed. PasswordHash = SHA256 of the test password:
        // admin@test.com / Admin123!, user@test.com / User123!
        builder.HasData(
            new User
            {
                Id = 1,
                Email = "admin@test.com",
                PasswordHash = "3eb3fe66b31e3b4d10fa70b5cad49c7112294af6ae4e476a1c405155d45aa121",
                Role = Roles.Admin,
                Money = 1000m
            },
            new User
            {
                Id = 2,
                Email = "user@test.com",
                PasswordHash = "bc5848f227cc161eb5f68dfe98cb13110a9c843ce69e953a88107d865583d397",
                Role = Roles.User,
                Money = 500m
            }
        );
    }
}