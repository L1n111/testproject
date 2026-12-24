using Firebase.Auth;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using testproject.Services;
using testproject.Views;

namespace testproject.ViewModels;

using Firebase.Auth;
using Firebase.Auth.Providers;
using Firebase.Auth.Repository;
using Firebase.Database;
using Firebase.Database.Query;

internal class RegisterPageViewModel : ViewModelBase
{
    public ICommand RegisterCommand { get; set; }
    public RegisterPageViewModel()
    {
        RegisterCommand = new Command(Register);
        BirthDate = DateTime.Today; // Default date
    }

    private static string _name;
    public string Name
    {
        get => _name;
        set
        {
            _name = value;
            OnPropertyChanged();
        }
    }

    private static string _email;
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

    private string _confirmPassword;
    public string ConfirmPassword
    {
        get => _confirmPassword;
        set
        {
            _confirmPassword = value;
            OnPropertyChanged();
        }
    }

    private static DateTime _birthDate;
    public DateTime BirthDate
    {
        get => _birthDate;
        set
        {
            _birthDate = value;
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

    public static async Task<bool> RegisterUserAsync(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            await Application.Current.MainPage.DisplayAlertAsync("Register Error", "Email and password cannot be empty", "OK");
            return false;
        }

        try
        {
            var respondAuthUserData = await DataRepo.authConnectionClient.CreateUserWithEmailAndPasswordAsync(email, password);
            DataRepo.CurrentUserUid = DataRepo.authConnectionClient.User.Uid;

            await DataRepo.fireBaseConnectionClient
                .Child("users")
                .Child(DataRepo.CurrentUserUid)
                .PutAsync(new
                {
                    Uid = DataRepo.CurrentUserUid,
                    Email = email,
                    Name = _name,
                    Birthday = _birthDate.ToString("yyyy-MM-dd")
                });
            await DataRepo.LoadGenresAsync();
            return true;
        }
        catch (FirebaseAuthException ex)
        {
            string errorMessage = ex.Reason switch
            {
                AuthErrorReason.EmailExists => "An account with this email already exists.",
                AuthErrorReason.WeakPassword => "Password is too weak (must be at least 6 characters).",
                AuthErrorReason.InvalidEmailAddress => "The email address format is invalid.",
                _ => "Registration failed. Please try again."
            };

            await Application.Current.MainPage.DisplayAlertAsync("Register Error", errorMessage, "OK");
            return false;
        }
    }

    private async void Register()
    {
        if (await RegisterUserAsync(_email, _password))
            await Shell.Current.GoToAsync($"//{nameof(CoLView)}");
    }

    private void ShowError(string message)
    {
        ErrorMessage = message;
        IsErrorVisible = true;
    }
}

