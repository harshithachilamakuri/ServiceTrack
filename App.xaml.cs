using ServiceTrack.Data;
using ServiceTrack.Models;

namespace ServiceTrack;

public partial class App : Application
{
    // Database instance
    public static Database Database { get; private set; } = null!;

    // Currently logged-in user
    public static User? CurrentUser { get; set; }
    public static string? LoggedInPhone { get; set; }

    public App()
    {
        InitializeComponent();

        // Initialize SQLite DB
        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "services.db3");
        Database = new Database(dbPath);

        // Start UI FIRST (never block UI thread)
        MainPage = new NavigationPage(new LoginPage());

        // Run background tasks AFTER UI is ready
        Dispatcher.Dispatch(async () =>
        {
            await SeedUsersAsync();
            await SeedRequestsAsync();
        });
    }

    // ===========================
    // Seed dummy users (safe)
    // ===========================
    private static async Task SeedUsersAsync()
    {
        var users = await Database.GetAllUsersAsync();

        if (!users.Any(u => u.Username == "admin"))
        {
            await Database.SaveUserAsync(new User
            {
                Username = "admin",
                Password = "1234",
                Role = "Admin"
            });
        }

        if (!users.Any(u => u.Username == "cust"))
        {
            await Database.SaveUserAsync(new User
            {
                Username = "cust",
                Password = "1234",
                Role = "Customer"
            });
        }
    }

    // ===========================
    // Seed dummy service requests
    // ===========================
    private static async Task SeedRequestsAsync()
    {
        var cust1 = await Database.GetUserAsync("cust", "1234");

        if (cust1 != null)
        {
            await Database.SaveRequestAsync(new ServiceRequest
            {
                Title = "AC Repair",
                Description = "Air conditioner not cooling",
                Status = "Pending",
                UserId = cust1.Id
            });
        }
    }
}
