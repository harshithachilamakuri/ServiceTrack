using ServiceTrack.Models;
using ServiceTrack.Services;

namespace ServiceTrack;

public partial class CustomerHomePage : ContentPage
{
    private readonly User _currentUser;
    private bool _notificationShown;

    public CustomerHomePage(User currentUser)
    {
        InitializeComponent();
        _currentUser = currentUser;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        // Ensure notification logic runs only once per page load
        if (_notificationShown)
            return;

        _notificationShown = true;

        // Run safely in background
        _ = ShowLatestStatusNotificationAsync();
    }

    private async Task ShowLatestStatusNotificationAsync()
    {
        try
        {
            // Safety checks
            if (App.Database == null)
                return;

            if (string.IsNullOrWhiteSpace(App.LoggedInPhone))
                return;

            var requestService = new RequestService(App.Database);

            // 🔔 Always notify latest service status on login
            await requestService.NotifyLatestStatusForCustomerAsync(
                App.LoggedInPhone
            );
        }
        catch (Exception ex)
        {
            // Never crash UI in Release mode
            System.Diagnostics.Debug.WriteLine(
                $"Customer notification error: {ex.Message}"
            );
        }
    }

    private async void OnTrackRequestsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new TrackRequestsPage(_currentUser));
    }
}
