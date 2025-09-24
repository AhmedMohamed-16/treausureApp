using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TreasuryApp.Client.Services;
using Avalonia.Controls;
using System.Security.Cryptography;
using System.IO;
using TreasuryApp.Client.Views; // Add this using directive for correct namespace

namespace TreasuryApp.Client.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        private readonly ApiService _apiService;
        private readonly Window _window;

        [ObservableProperty]
        private string username;

        [ObservableProperty]
        private string password;

        [ObservableProperty]
        private string errorMessage;

        public LoginViewModel(ApiService apiService, Window window)
        {
            _apiService = apiService;
            _window = window;
        }

        public bool CanLogin => !string.IsNullOrWhiteSpace(Username) && !string.IsNullOrWhiteSpace(Password);

        [RelayCommand]
        public async Task Login()
        {
            ErrorMessage = string.Empty;
            try
            {
                var result = await _apiService.LoginAsync(Username, Password);
                if (result == null)
                {
                    ErrorMessage = "Invalid credentials.";
                    return;
                }
                SaveTokenSecure(result.Token);
                var dashboard = new DashboardView();
                _window.Content = dashboard;
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
        }

        private void SaveTokenSecure(string token)
        {
            // Windows: Data Protection API (DPAPI)
            var data = Encoding.UTF8.GetBytes(token);
            var protectedData = ProtectedData.Protect(data, null, DataProtectionScope.CurrentUser);
            File.WriteAllBytes("user.jwt", protectedData);

            // For cross-platform, use a library like Xamarin.Essentials SecureStorage or OS-specific APIs.
            // This example is Windows-only.
        }

        private class LoginResponse
        {
            public string Token { get; set; }
        }
    }
}