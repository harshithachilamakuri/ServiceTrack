using ServiceTrack.Models;

namespace ServiceTrack;

public partial class ProfilePage : ContentPage
{
    private readonly User _user;

    public ProfilePage(User user)
    {
        InitializeComponent();

        // 🔐 HARD GUARANTEE — never allow null
        _user = user ?? throw new ArgumentNullException(nameof(user));
    }

    // ✅ ALL UI logic moved here
    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadProfile();
    }

    // ✅ SAFE: UI is fully initialized here
    private void LoadProfile()
    {
        NameLabel.Text = _user.Username ?? "-";
        PhoneLabel.Text = _user.Phone ?? "-";
        EmailLabel.Text = _user.Email ?? "-";
        RoleLabel.Text = _user.Role ?? "-";
        BusinessLabel.Text = _user.BusinessName ?? "-";

        NameEntry.Text = _user.Username;
        BusinessEntry.Text = _user.BusinessName;
    }

    private void OnEditClicked(object sender, EventArgs e)
    {
        NameLabel.IsVisible = false;
        BusinessLabel.IsVisible = false;

        NameEntry.IsVisible = true;
        BusinessEntry.IsVisible = true;

        SaveButton.IsVisible = true;
        EditButton.IsVisible = false;
    }

    // ✅ async Task wrapped safely
    private async void OnSaveClicked(object sender, EventArgs e)
    {
        try
        {
            _user.Username = NameEntry.Text;
            _user.BusinessName = BusinessEntry.Text;

            await App.Database.UpdateUserAsync(_user);

            NameLabel.Text = _user.Username;
            BusinessLabel.Text = _user.BusinessName;

            NameLabel.IsVisible = true;
            BusinessLabel.IsVisible = true;
            NameEntry.IsVisible = false;
            BusinessEntry.IsVisible = false;
            SaveButton.IsVisible = false;
            EditButton.IsVisible = true;

            await DisplayAlert("Success", "Profile updated successfully!", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }
}
