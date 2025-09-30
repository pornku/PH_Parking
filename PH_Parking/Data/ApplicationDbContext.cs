using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PH_Parking.Models;
using System.Xml.Linq;

namespace PH_Parking.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Slot> Slots { get; set; }
        public DbSet<RegistrationSlot> RegistrationSlots { get; set; }
        public DbSet<DateSetting> DateSettings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {           

            modelBuilder.Entity<RegistrationSlot>().HasKey(table => new {
                table.SlotId,
                table.ApplicationUserId
            });

            #region DataSetting
            modelBuilder.Entity<DateSetting>().HasData(
                 //new DateSetting 
                 //{ 
                 //    Id = 1,
                 //    Year = "2569",
                 //    RoundYear = "1 พฤศจิกายน 2568  - 31 ตุลาคม 2569",
                 //    Value = "2025-10-9 09:00",
                 //    ValueBetween = "9 ตุลาคม 2568 เวลา 09:00 - 12:00 น.",
                 //    RegisterDate = "1 - 6 ตุลาคม 2568",                    
                 //    PayDate = "10-28 ตุลาคม 2568",
                 //    StartDate = new DateTime(2025,10,1,9,0,0),
                 //    EndDate = new DateTime(2025, 10, 6, 23, 59, 59),
                 //    Description = "ที่จอดรถยนต์ภายใน โซน1,2,3 (ช่องที่ 1 - 26)(ราคา 1,000 บาท/ปี) โซน4 (ช่องที่ 27 - 32)(ราคา 500 บาท/ปี) รวมมีจำนวนช่องจอดทั้งหมด 31 ช่อง",
                 //});

                 new DateSetting
                 {
                     Id = 1,
                     Year = "2569",
                     RoundYear = "1 พฤศจิกายน 2568  - 31 ตุลาคม 2569",
                     Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm"), //"2025-10-9 09:00",
                     ValueBetween = "9 ตุลาคม 2568 เวลา 09:00 - 12:00 น.",
                     RegisterDate = "1 - 6 ตุลาคม 2568",
                     PayDate = "10-28 ตุลาคม 2568",
                     StartDate = DateTime.Now,
                     EndDate = DateTime.Now.AddHours(3),
                     Description = "ที่จอดรถยนต์ภายใน โซน1,2,3 (ช่องที่ 1 - 26)(ราคา 1,000 บาท/ปี) โซน4 (ช่องที่ 27 - 32)(ราคา 500 บาท/ปี) รวมมีจำนวนช่องจอดทั้งหมด 31 ช่อง",
                 });
            #endregion

            #region Slot
            modelBuilder.Entity<Slot>().HasData(
                new Slot { Id = 1, Name = "1", Price = 1000, IsCheck = false },
                new Slot { Id = 2, Name = "2", Price = 1000, IsCheck = false },
                new Slot { Id = 3, Name = "3", Price = 1000, IsCheck = false },
                new Slot { Id = 4, Name = "4", Price = 1000, IsCheck = false },
                new Slot { Id = 5, Name = "5", Price = 1000, IsCheck = false },
                new Slot { Id = 6, Name = "6", Price = 1000, IsCheck = false },
                new Slot { Id = 7, Name = "7", Price = 1000, IsCheck = false },
                new Slot { Id = 8, Name = "8", Price = 1000, IsCheck = false },
                new Slot { Id = 9, Name = "9", Price = 1000, IsCheck = false },
                new Slot { Id = 10, Name = "10", Price = 1000, IsCheck = false },
                new Slot { Id = 11, Name = "11", Price = 1000, IsCheck = false },
                new Slot { Id = 12, Name = "12", Price = 1000, IsCheck = false },
                new Slot { Id = 13, Name = "13", Price = 1000, IsCheck = false },
                new Slot { Id = 14, Name = "14", Price = 1000, IsCheck = false },
                new Slot { Id = 15, Name = "15", Price = 1000, IsCheck = false },
                new Slot { Id = 16, Name = "16", Price = 1000, IsCheck = false },
                new Slot { Id = 17, Name = "17", Price = 1000, IsCheck = false },
                new Slot { Id = 18, Name = "18", Price = 1000, IsCheck = false },
                new Slot { Id = 19, Name = "19", Price = 1000, IsCheck = false },
                new Slot { Id = 20, Name = "20", Price = 1000, IsCheck = false },
                new Slot { Id = 21, Name = "21", Price = 1000, IsCheck = false },
                new Slot { Id = 22, Name = "22", Price = 1000, IsCheck = false },
                new Slot { Id = 23, Name = "23", Price = 1000, IsCheck = false },
                new Slot { Id = 24, Name = "24", Price = 1000, IsCheck = false },
                new Slot { Id = 25, Name = "25", Price = 1000, IsCheck = false },
                new Slot { Id = 26, Name = "26", Price = 1000, IsCheck = false },
                new Slot { Id = 27, Name = "27", Price = 500, IsCheck = false },
                new Slot { Id = 28, Name = "28", Price = 500, IsCheck = false },
                new Slot { Id = 29, Name = "29", Price = 500, IsCheck = false },
                new Slot { Id = 30, Name = "30", Price = 500, IsCheck = false },
                new Slot { Id = 31, Name = "31", Price = 500, IsCheck = false },
                new Slot { Id = 32, Name = "32", Price = 500, IsCheck = false });



            //new Slot { Id = 20, Name = "32", Price = 500, IsCheck = false },
            //new Slot { Id = 21, Name = "33", Price = 500, IsCheck = false },
            //new Slot { Id = 22, Name = "34", Price = 500, IsCheck = false },
            //new Slot { Id = 23, Name = "35", Price = 500, IsCheck = false },
            //new Slot { Id = 24, Name = "36", Price = 500, IsCheck = false });
            #endregion


            base.OnModelCreating(modelBuilder);
            this.Seeds(modelBuilder);
        }

        private void Seeds(ModelBuilder builder)
        {
            string ADMIN_ID = "02174cf0–9412–4cfe-afbf-59f706d72cf6";
            string ROLE_ID = "341743f0-asd2–42de-afbf-59kmkkmk72cf6";

            //seed admin role
            builder.Entity<IdentityRole>().HasData(
                new IdentityRole
                {
                    Name = "Administrator",
                    NormalizedName = "ADMINISTRATOR",
                    Id = ROLE_ID,
                    ConcurrencyStamp = ROLE_ID,                    
                });

            // create user
            var appUser = new ApplicationUser
            {
                Id = ADMIN_ID,
                Email = "admin@example.com",
                EmailConfirmed = true,
                UserName = "admin@example.com",
                NormalizedUserName = "ADMIN@EXAMPLE.COM",
                
                Name = "Administrator",
                CarNumber = "-",
                Phone = "-",
                CreateTime = DateTime.Now,
            };

            //set user password
            PasswordHasher<ApplicationUser> ph = new PasswordHasher<ApplicationUser>();
            appUser.PasswordHash = ph.HashPassword(appUser, "123456");

            //seed user
            builder.Entity<ApplicationUser>().HasData(appUser);

            //set user role to admin
            builder.Entity<IdentityUserRole<string>>().HasData(new IdentityUserRole<string>
            {
                RoleId = ROLE_ID,
                UserId = ADMIN_ID
            });
        }

    }
}