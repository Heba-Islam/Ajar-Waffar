using Ajar_Waffer.Domain.Entities.ChatModule;
using Ajar_Waffer.Domain.Entities.FavoriteItemModule;
using Ajar_Waffer.Domain.Entities.IdentityModule;
using Ajar_Waffer.Domain.Entities.ItemModule;
using Ajar_Waffer.Domain.Entities.NotificationModule;
using Ajar_Waffer.Domain.Entities.RentalRequestModule;
using Ajar_Waffer.Domain.Entities.ReportModule;
using Ajar_Waffer.Domain.Entities.ReviewModule;
using Ajar_Waffer.Persistence.Data.Configurations;
using Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using Message = Ajar_Waffer.Domain.Entities.ChatModule.Message;

namespace Ajar_Waffer.Persistence.Data.DbContexts
{
    public class Ajar_WafferDbContext : IdentityDbContext<ApplicationUser>
    {
        public Ajar_WafferDbContext(DbContextOptions<Ajar_WafferDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            #region User - Address Configuration
            // Configure the relationship between ApplicationUser and Address

            builder.Entity<ApplicationUser>()
                .HasOne(a => a.Address)
                .WithOne(ad => ad.User)
                .HasForeignKey<Address>(ad => ad.UserId);
            builder.Entity<ApplicationUser>().ToTable("Users");

            builder.Entity<ApplicationUser>().Ignore(u => u.FullName);
            #endregion

            builder.Entity<ItemImages>()
            .ToTable("ItemImages");

            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        }

        public DbSet<OtpCode> OtpCodes { get; set; }
        public DbSet<Message> Messages { get; set; }

        public DbSet<Item> Items { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<ItemImages> ItemImages { get; set; }
        public DbSet<Review> Reviews { get; set; }

        public DbSet<UserDevice> userDevices { get; set; }
        public DbSet<RentalRequest> RentalRequests { get; set; }

        public DbSet<FavoriteItem> favoriteItems { get; set; }

        public DbSet<UserNotification> UserNotifications { get; set; }
        public DbSet<Report> Reports { get; set; }
        public DbSet<Attachments> Attachments { get; set; }


    }
}
