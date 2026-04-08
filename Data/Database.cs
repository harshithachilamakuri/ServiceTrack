using SQLite;
using ServiceTrack.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceTrack.Data
{
    public class Database
    {
        private readonly SQLiteAsyncConnection _db;

        public Database(string dbPath)
        {
            _db = new SQLiteAsyncConnection(dbPath);

            // Create tables
            _db.CreateTableAsync<User>().Wait();
            _db.CreateTableAsync<Service>().Wait();
            _db.CreateTableAsync<ServiceRequest>().Wait();
        }

        // =====================
        // USER TABLE OPERATIONS
        // =====================

        // Login using phone number and password
        public Task<User> GetUserByPhoneAndPasswordAsync(string phone, string password)
        {
            return _db.Table<User>()
                .Where(u => u.Phone == phone && u.Password == password)
                .FirstOrDefaultAsync();
        }

        // Check if user already exists
        public Task<User> GetUserByPhoneAsync(string phone)
        {
            return _db.Table<User>()
                .Where(u => u.Phone == phone)
                .FirstOrDefaultAsync();
        }

        // Save or update user record
        public Task<int> SaveUserAsync(User user)
        {
            if (user.Id != 0)
                return _db.UpdateAsync(user);
            else
                return _db.InsertAsync(user);
        }

        public Task<User> GetUserAsync(string username, string password)
        {
            return _db.Table<User>()
                .Where(u => u.Username == username && u.Password == password)
                .FirstOrDefaultAsync();
        }

        public Task<List<User>> GetAllUsersAsync()
        {
            return _db.Table<User>().ToListAsync();
        }

        // ✅ Fetch user by ID (for Profile page)
        public Task<User> GetUserByIdAsync(int userId)
        {
            return _db.Table<User>()
                .Where(u => u.Id == userId)
                .FirstOrDefaultAsync();
        }

        // ✅ Update only the password (for Profile page)
        public async Task<int> UpdateUserPasswordAsync(int userId, string newPassword)
        {
            var user = await GetUserByIdAsync(userId);
            if (user != null)
            {
                user.Password = newPassword;
                return await _db.UpdateAsync(user);
            }
            return 0;
        }

        // ✅ Optional helper: get any available user (used in ProfilePage sample)
        public Task<User> GetLoggedInUserAsync()
        {
            // NOTE: Replace with your own session logic if available
            return _db.Table<User>().FirstOrDefaultAsync();
        }

        // =====================
        // SERVICE TABLE OPERATIONS
        // =====================

        public Task<List<Service>> GetServicesAsync()
        {
            return _db.Table<Service>().ToListAsync();
        }

        public Task<int> SaveServiceAsync(Service service)
        {
            if (service.Id != 0)
                return _db.UpdateAsync(service);
            else
                return _db.InsertAsync(service);
        }

        public Task<int> DeleteServiceAsync(Service service)
        {
            return _db.DeleteAsync(service);
        }

        // =====================
        // SERVICE REQUEST TABLE OPERATIONS
        // =====================

        public Task<int> SaveRequestAsync(ServiceRequest request)
        {
            if (request.Id != 0)
                return _db.UpdateAsync(request);
            else
                return _db.InsertAsync(request);
        }

        public Task<List<ServiceRequest>> GetRequestsAsync()
        {
            return _db.Table<ServiceRequest>().ToListAsync();
        }

        public Task<List<ServiceRequest>> GetRequestsByUserAsync(int userId)
        {
            return _db.Table<ServiceRequest>()
                      .Where(r => r.UserId == userId)
                      .ToListAsync();
        }

        public Task<int> DeleteRequestAsync(ServiceRequest request)
        {
            return _db.DeleteAsync(request);
        }

        // Update an existing user
        public Task<int> UpdateUserAsync(User user)
        {
            return _db.UpdateAsync(user);
        }
        public async Task<List<Service>> GetServicesByPhoneAsync(string phone)
        {
            return await _db.Table<Service>()
                .Where(s => s.ShopkeeperPhone == phone)
                .ToListAsync();
        }
        public Task<int> UpdateRequestAsync(ServiceRequest request)
      => _db.UpdateAsync(request);
        public async Task<List<Service>> GetUnnotifiedServicesForCustomerAsync(string customerPhone)
        {
            return await _db
                .Table<Service>()
                .Where(s => s.CustomerPhone == customerPhone && !s.CustomerNotified)
                .ToListAsync();
        }
        public async Task<Service?> GetLatestServiceForCustomerAsync(string customerPhone)
        {
            return await _db
                .Table<Service>()
                .Where(s => s.CustomerPhone == customerPhone)
                .OrderByDescending(s => s.CreatedAt)
                .FirstOrDefaultAsync();
        }





    }
}
