using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using testproject.Models;
using testproject.Services;
using testproject.Views;

namespace testproject.ViewModels;

using Firebase.Auth;
using Firebase.Auth.Providers;
using Firebase.Auth.Repository;
using Firebase.Database;
using Firebase.Database.Query;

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
        if (await CheckUserAuthAsync(_email, _password))
            await Shell.Current.GoToAsync($"//{nameof(CoLView)}");

    }

    public static async Task<bool> CheckUserAuthAsync(string email, string password)
    {
        if (email == null || password == null)
        {
            return false;
        }
        try
        {
            var respondAuthUserData = await DataRepo.authConnectionClient.SignInWithEmailAndPasswordAsync(email, password);
            DataRepo.CurrentUserUid = DataRepo.authConnectionClient.User.Uid;
            await DataRepo.LoadGenresAsync();
            await DataRepo.LoadSongsAsync();
            return true;
        }
        catch (FirebaseAuthException ex)
        {

            await Application.Current.MainPage.DisplayAlertAsync("Login Error", "Wrong credentials", "OK");
            return false;
        }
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
