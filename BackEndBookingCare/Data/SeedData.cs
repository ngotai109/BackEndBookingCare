using BackEndBookingCare.Models;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;
using System;
using System.Linq;

namespace BackEndBookingCare.Data
{
    public static class SeedData
    {
        private static AppDbContext context;
        private static UserManager<AppUser> userManager;
        public static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            string[] roleNames = { "Admin", "Doctor", "Patient" };

            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }
        }

        public static async Task SeedDataDoctorAsync(UserManager<AppUser> userManager, AppDbContext context)
        {
          
        var existedUser = await userManager.FindByEmailAsync("tai@example.com");

                if (existedUser == null)
                {
                    var user = new AppUser
                    {
                        FullName = "Ngô Khắc Tài",
                        Gender = "Nam",
                        BirthOfDate = DateTime.ParseExact("10/09/2003", "dd/MM/yyyy", null),
                        Address = "Nghệ An",
                        UserName = "taikhac",
                        Email = "tai@example.com",
                        CreatedAt = DateTime.Now
                        ,EmailConfirmed = true
                    };

                    var result = await userManager.CreateAsync(user, "Admin@123");

                    if (!result.Succeeded)
                    {
                        Console.WriteLine("Lỗi tạo user");
                        return;
                    }

                    // Gán role Doctor
                    await userManager.AddToRoleAsync(user, "Doctor");

                    existedUser = user;
                }

                // 2. Seed Specialties
                if (!context.Specialties.Any())
                {
                    context.Specialties.Add(new Specialty { Name = "Tim mạch" });
                    context.Specialties.Add(new Specialty { Name = "Nhi khoa" });
                    await context.SaveChangesAsync();
                }

                // 3. Seed Rooms
                if (!context.Rooms.Any())
                {
                    context.Rooms.Add(new Room { Name = "Phòng 101", Capacity = 20 });
                    context.Rooms.Add(new Room { Name = "Phòng 102", Capacity = 25 });
                    await context.SaveChangesAsync();
                }

                // 4. Seed Doctor
                var existedDoctor = context.Doctors
                    .FirstOrDefault(x => x.UserId == existedUser.Id);

                if (existedDoctor == null)
                {
                    var doctor = new Doctor
                    {
                        Degree = "Thạc sĩ",
                        YearsOfExp = 5,
                        SpecialtyId = 1,
                        RoomId = 1,
                        UserId = existedUser.Id
                    };

                    context.Doctors.Add(doctor);
                    await context.SaveChangesAsync();
                }
            }
        public static async Task SeedDataAdminAsync(UserManager<AppUser> userManager, AppDbContext context)
        {
            var existedAdmin = await userManager.FindByEmailAsync("taikhacngo12@gmail.com");
            if (existedAdmin != null) return;

            var admin = new AppUser
            {
                FullName = "Admin Ngô Khắc Tài",
                Gender = "Nam",
                BirthOfDate = DateTime.ParseExact("16/07/2008", "dd/MM/yyyy", null),
                Address = "Nghệ An",
                UserName = "admin01",
                Email = "taikhacngo12@gmail.com",
                CreatedAt = DateTime.Now,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(admin, "Admin@123");

            if (!result.Succeeded)
            {
                Console.WriteLine("Lỗi tạo Admin");
                return;
            }

            await userManager.AddToRoleAsync(admin, "Admin");
        }
    }
}
