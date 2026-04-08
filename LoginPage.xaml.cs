using ServiceTrack.Models;
using ServiceTrack.Services;
namespace ServiceTrack
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            string phone = PhoneEntry.Text?.Trim();
            string password = PasswordEntry.Text?.Trim();

            if (string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(password))
            {
                await DisplayAlert("Error", "Please enter both phone number and password.", "OK");
                return;
            }

            var user = await App.Database.GetUserByPhoneAndPasswordAsync(phone, password);


            if (user != null)
            {
                if (user.Role == "Customer")
                {
                    // Set global state only
                    App.CurrentUser = user;
                    App.LoggedInPhone = user.Phone;

                    // JUST navigate — nothing else
                    await Navigation.PushAsync(new CustomerHomePage(user));
                }



                else
                    await Navigation.PushAsync(new HomePage(user)); // for admin/shopkeeper
            }
            else
            {
                await DisplayAlert("Error", "Invalid credentials", "OK");
            }
        }

        private async void OnRegisterClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new RegisterPage());
        }
    }
}
