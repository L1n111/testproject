using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using testproject.Models;
using testproject.Services;
using testproject.Views;

namespace testproject.ViewModels
{
    internal class LoginPageViewModel : ViewModelBase
    {
        public ICommand SignInCommand { get; set; }
        public ICommand GoToRegister { get; set; }
        public LoginPageViewModel()
        {
            SignInCommand = new Command(SignIn);
            GoToRegister = new Command(GoToRegisterAsync);
        }
        private string _email;
        public string Email
        {
            get => _email;
            set
            {
                _email = value;
                OnPropertyChanged();
            }
        }
        private string _password;
        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged();
            }
        }
        private string _errorMessage;

        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                _errorMessage = value;
                OnPropertyChanged();
            }
        }
        private bool _isErrorVisible;
        public bool IsErrorVisible
        {
            get => _isErrorVisible;
            set
            {
                _isErrorVisible = value;
                OnPropertyChanged();
            }
        }

        private async void SignIn()
        {
            if (await DataRepo.CheckUserAuthAsync(_email, _password))
                await Shell.Current.GoToAsync($"//{nameof(CoLView)}");

        }
        private void ShowError(string message)
        {
            ErrorMessage = message;
            IsErrorVisible = true; // Makes the label appear
        }
        private async void GoToRegisterAsync()
        {
            await Shell.Current.GoToAsync($"//{nameof(RegisterPage)}");
        }

    }
}
