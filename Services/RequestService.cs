using ServiceTrack.Data;
using ServiceTrack.Models;

namespace ServiceTrack.Services;

public class RequestService
{
    private readonly Database _db;

    public RequestService(Database db)
    {
        _db = db;
    }

    // ✅ ADD THIS METHOD
    public async Task UpdateServiceStatusAsync(Service service, string newStatus)
    {
        if (service.Status == newStatus)
            return;

        service.Status = newStatus;
        service.CustomerNotified = false;

        await _db.SaveServiceAsync(service); // or UpdateServiceAsync if you have it

        // 🔔 Notification in drawer
        NotificationService.Show(
            "Service Update",
            $"service \"{service.ItemName}\" status is now {service.Status}"
        );
    }
    public async Task NotifyPendingServicesForCustomerAsync(string customerPhone)
    {
        var pendingServices =
            await _db.GetUnnotifiedServicesForCustomerAsync(customerPhone);

        foreach (var service in pendingServices)
        {
            NotificationService.Show(
                "Service Update",
                $"Your service \"{service.ItemName}\" is now {service.Status}"
            );

            service.CustomerNotified = true;
            await _db.SaveServiceAsync(service);
        }
    }
    public async Task NotifyLatestStatusForCustomerAsync(string customerPhone)
    {
        var service = await _db.GetLatestServiceForCustomerAsync(customerPhone);

        if (service == null)
            return;

        NotificationService.Show(
            "Service Status",
            $"Your service \"{service.ItemName}\" is currently {service.Status}"
        );
    }



}
