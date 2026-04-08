using CommunityToolkit.Maui.Views;
using ServiceTrack.Models;
using ServiceTrack.Services;

namespace ServiceTrack;

public partial class ServiceDetailPopup : Popup
{
    private readonly Service _service;
    private readonly RequestService _requestService;

    public ServiceDetailPopup(Service service)
    {
        InitializeComponent();

        _service = service;
        _requestService = new RequestService(App.Database);

        // Populate UI
        ItemNameLabel.Text = service.ItemName;
        CustomerNameLabel.Text = $"Customer: {service.CustomerName}";
        CustomerPhoneLabel.Text = $"Phone: {service.CustomerPhone}";
        DescriptionLabel.Text = service.Description;
        TotalAmountLabel.Text = $"Total: ₹{service.TotalAmount}";
        AdvanceLabel.Text = $"Advance Paid: ₹{service.AdvancePaid}";
        RemainingLabel.Text = $"Remaining: ₹{service.Balance}";
        DeadlineLabel.Text = $"Deadline: {service.DeadlineString}";

        StatusPicker.SelectedItem = service.Status;
    }

    private async void OnSaveStatusClicked(object sender, EventArgs e)
    {
        var newStatus = StatusPicker.SelectedItem?.ToString();

        if (string.IsNullOrWhiteSpace(newStatus))
            return;

        await _requestService.UpdateServiceStatusAsync(_service, newStatus);

        Close();
    }

    private void OnCloseClicked(object sender, EventArgs e)
    {
        Close();
    }
}
