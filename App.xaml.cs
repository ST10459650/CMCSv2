using CMCSv2.Data;
using CMCSv2.Services;
using CMCSv2.ViewModels;
using CMCSv2.Views;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Json;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Data;
using System.IO;
using System.Windows;

namespace CMCSv2
{

    //Interaction logic for App.xaml

    public partial class App : Application
    {

        public IServiceProvider Services { get; private set; } = null!;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Build configuration (reads appsettings.json)

            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory()) // ensures appsettings.json is found
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables()
                .Build();

            // Setup dependency injection

            var services = new ServiceCollection();
            ConfigureServices(services, config);

            // Build Provider

            Services = services.BuildServiceProvider();

            //Initialize the database with seed data

            using (var scope = Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<CMCSContext>();
                try
                {
                    context.Database.Migrate();
                    DbInitializer.Initialize(context);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Database initialization failed:\n{ex.Message}",
                        "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }

                //Start the app (show login first, or main directly)

                var loginWindow = Services.GetRequiredService<LoginWindow>();
                loginWindow.Show();

            }
        }

        private void ConfigureServices(IServiceCollection services, IConfiguration config)
        {

            // Register configuration
            services.AddSingleton<IConfiguration>(config);

            // Register DbContext using the connection string from appsettings.json
            var conn = config.GetConnectionString("CmcsLocalDb")
                       ?? "Server=(localdb)\\MSSQLLocalDB;Database=CMCS;Trusted_Connection=True;";

            services.AddDbContext<Data.CMCSContext>(opts => opts.UseSqlServer(conn));

            // register domain services 

            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IClaimService, EfClaimService>();

            services.AddScoped<IFileStorageService>(sp =>
            {
                var cfg = sp.GetRequiredService<IConfiguration>();
                var ctx = sp.GetRequiredService<CMCSContext>();

                var basePath = Environment.ExpandEnvironmentVariables(
                    cfg["FileStorage:BasePath"] ?? "%LOCALAPPDATA%\\CMCSv2\\uploads");

                return new LocalFileStorageService(basePath, ctx);
            });         

            //Register Windows & ViewModels

            services.AddTransient<LoginViewModel>();
            services.AddTransient<LoginWindow>();
            services.AddTransient<MainWindow>();
            services.AddTransient<MainViewModel>();

        }
    }

}
