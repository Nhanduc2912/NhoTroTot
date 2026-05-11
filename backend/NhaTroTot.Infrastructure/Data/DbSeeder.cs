using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NhaTroTot.Core.Entities;
using NhaTroTot.Core.Enums;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace NhaTroTot.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<AppDbContext>();
        var userMgr = services.GetRequiredService<UserManager<User>>();
        var roleMgr = services.GetRequiredService<RoleManager<IdentityRole<int>>>();

        await db.Database.MigrateAsync(); // Auto-apply pending migrations

        // Seed Roles
        var roles = new[] { "Landlord", "Tenant" };
        foreach (var role in roles)
        {
            if (!await roleMgr.RoleExistsAsync(role))
            {
                await roleMgr.CreateAsync(new IdentityRole<int>(role));
            }
        }

        // Seed landlord demo
        if (!db.Users.Any())
        {
            var landlord = new User
            {
                UserName = "landlord@demo.com",
                Email = "landlord@demo.com",
                FullName = "Nguyễn Văn A (Chủ trọ)",
                Role = UserRole.Landlord,
                EmailConfirmed = true
            };
            var createLandlord = await userMgr.CreateAsync(landlord, "Demo@123456");
            if (createLandlord.Succeeded)
            {
                await userMgr.AddToRoleAsync(landlord, "Landlord");
            }

            var tenant = new User
            {
                UserName = "tenant@demo.com",
                Email = "tenant@demo.com",
                FullName = "Trần Thị B (Sinh viên)",
                Role = UserRole.Tenant,
                EmailConfirmed = true
            };
            var createTenant = await userMgr.CreateAsync(tenant, "Demo@123456");
            if (createTenant.Succeeded)
            {
                await userMgr.AddToRoleAsync(tenant, "Tenant");
            }
        }
    }
}
