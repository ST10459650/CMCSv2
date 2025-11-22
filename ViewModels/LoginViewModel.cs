using CMCSv2.Data;
using CMCSv2.Models;
using CMCSv2.Services;
using CMCSv2.Views;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace CMCSv2.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {

        private readonly CMCSContext _context;
        private readonly IServiceProvider _serviceProvider;

        private string _username = string.Empty;
        private string _password = string.Empty;
        private string _statusMessage = string.Empty;
        public string Username
        {
            get => _username;
            set => SetProperty(ref _username, value);
        }

        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public ICommand LoginCommand { get; }
        public ICommand ExitCommand { get; }

        public LoginViewModel(CMCSContext context, IServiceProvider serviceProvider)
        {
            _context = context;
            _serviceProvider = serviceProvider;

            LoginCommand = new RelayCommand(async _ => await LoginAsync());
            ExitCommand = new RelayCommand(_ => Application.Current.Shutdown());
        }

        private async Task LoginAsync()
        {


            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            {
                MessageBox.Show("Please enter both username and password.");
                return;
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == Username && u.PasswordHash == Password);


            if (user == null)
            {
                MessageBox.Show("Invalid credentials.");
                return;
            }

            SessionManager.UserId = user.Id;
            SessionManager.Username = user.Username;


            MessageBox.Show($"Welcome, {user.Username}!");

            try
            {
                // Get MainWindow via DI
                var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();

                // Make it the application's MainWindow so closing the login window won't shut the app
                Application.Current.MainWindow = mainWindow;

                // Show the main window
                mainWindow.Show();

                // Close only the login window
                var loginWindow = Application.Current.Windows
                    .OfType<LoginWindow>()
                    .FirstOrDefault();

                loginWindow?.Close();
            }
            catch (Exception ex)
            {
                // Show any errors that happen while creating/showing MainWindow
                MessageBox.Show($"Failed to open main window: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);

            }
        }
    }
}
