using Microsoft.AspNetCore.Identity;
using WebBanHang.Models;

namespace WebBanHang.Data
{
    public static class DbInitializer
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

            // Tạo DB nếu chưa có
            context.Database.EnsureCreated();

            // Seed Roles
            string[] roleNames = { "Admin", "Customer" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // Seed Admin User
            if (await userManager.FindByEmailAsync("admin@store.com") == null)
            {
                var adminUser = new ApplicationUser
                {
                    UserName = "admin@store.com",
                    Email = "admin@store.com",
                    FullName = "Administrator",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, "Admin@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // Seed Customer User
            if (await userManager.FindByEmailAsync("user@store.com") == null)
            {
                var customerUser = new ApplicationUser
                {
                    UserName = "user@store.com",
                    Email = "user@store.com",
                    FullName = "Customer",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(customerUser, "User@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(customerUser, "Customer");
                }
            }

            if (!context.Vouchers.Any(v => v.Code == "LAB05"))
            {
                context.Vouchers.Add(new Voucher
                {
                    Code = "LAB05",
                    DiscountType = "Percent",
                    Value = 10,
                    MinOrderAmount = 0,
                    IsActive = true,
                    StartDate = DateTime.Now.AddDays(-1),
                    EndDate = DateTime.Now.AddYears(1)
                });
            }

            if (!context.Vouchers.Any(v => v.Code == "FREESHIP"))
            {
                context.Vouchers.Add(new Voucher
                {
                    Code = "FREESHIP",
                    DiscountType = "FreeShip",
                    Value = 0,
                    MinOrderAmount = 0,
                    IsActive = true,
                    StartDate = DateTime.Now.AddDays(-1),
                    EndDate = DateTime.Now.AddYears(1)
                });
            }

            await context.SaveChangesAsync();
        }
    }
}
