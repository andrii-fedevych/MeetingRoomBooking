using MeetingRoomBooking.Api.Data;
using MeetingRoomBooking.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace MeetingRoomBooking.Api;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        var connectionStrings = builder.Configuration.GetConnectionString("Connection");
        builder.Services.AddDbContext<RoomBookingDbContext>(
            options => options.UseSqlServer(connectionStrings));

        builder.Services.AddScoped<IRoomRepository, RoomRepository>();
        builder.Services.AddScoped<IBookingRepository, BookingRepository>();
        builder.Services.AddScoped<IBookingService, BookingService>();
        builder.Services.AddScoped<IRoomServices, RoomServices>();

        builder.Services.AddScoped<IUserRepository, UserRepository>();
        builder.Services.AddScoped<IAuthService, AuthService>();
        builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(JwtOptions.SectionName));
        builder.Services.AddSingleton<ITokenService, JwtTokenService>();

        var paymentSection = builder.Configuration.GetSection(PaymentOptions.SectionName);
        builder.Services.Configure<PaymentOptions>(paymentSection);

        var paymentProvider = paymentSection["Provider"] ?? "Mock";
        switch (paymentProvider)
        {
            case "Mock":
                builder.Services.AddScoped<IPaymentProvider, MockPaymentProvider>();
                break;
            default:
                throw new InvalidOperationException($"Unknown payment provider: '{paymentProvider}'.");
        }

        builder.Services.AddScoped<IPaymentService, PaymentService>();

        if (!builder.Environment.IsEnvironment("Testing"))
            builder.Services.AddHostedService<PendingPaymentExpirationService>();

        builder.Services.AddControllers();
        builder.Services.AddSwaggerGen();

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            using var scope = app.Services.CreateScope();
            scope.ServiceProvider.GetRequiredService<RoomBookingDbContext>().Database.Migrate();
        }

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.RoutePrefix = string.Empty;
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
            });
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}
