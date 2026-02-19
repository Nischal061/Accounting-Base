using AccountingBase.Services;
using AccountingBase.Services.Interface;
using Microsoft.EntityFrameworkCore;

namespace AccountingBase;

public static class DiConfig
{
    public static void UseApplication(this WebApplicationBuilder builder)
    {
        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
                .UseSnakeCaseNamingConvention());
        
        builder.Services.AddControllersWithViews();
        
        builder.UseServices();
    }

    public static void UseServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<ILedgerService, LedgerService>();
    }
}