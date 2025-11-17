using System;
using System.IO;
using System.Linq;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MuhasebeApp.Data;

namespace MuhasebeApp
{
    public partial class App : Application
    {
        public static IConfiguration Configuration { get; private set; }
        public static AppDbContext DbContext { get; private set; }
        public static Models.User CurrentUser { get; set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            Configuration = builder.Build();

            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            optionsBuilder.UseSqlite(Configuration.GetConnectionString("DefaultConnection"));
            
            DbContext = new AppDbContext(optionsBuilder.Options);
            DbContext.Database.EnsureCreated();
            
            InitializeDefaultData();
        }

        private void InitializeDefaultData()
        {
            if (!DbContext.Users.Any())
            {
                var adminUser = new Models.User
                {
                    Username = "admin",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                    FullName = "Sistem Yöneticisi",
                    IsAdmin = true,
                    IsActive = true,
                    CreatedDate = DateTime.Now
                };
                
                DbContext.Users.Add(adminUser);
                DbContext.SaveChanges();
            }
        }

        protected override void OnExit(ExitEventArgs e)
        {
            DbContext?.Dispose();
            base.OnExit(e);
        }
    }
}