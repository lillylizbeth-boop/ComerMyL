using System.Collections.Generic;
using System.Linq;
using AppInterfaz.Models;

namespace AppInterfaz.Services
{
    public static class UserService
    {
        private static readonly List<AppUser> _users = new()
        {
            new AppUser { Username = "admin", Password = "admin123", Role = "Administrador" },
            new AppUser { Username = "personal", Password = "personal123", Role = "Personal" },
            new AppUser { Username = "cliente1", Password = "cliente123", Role = "Cliente" },
            new AppUser { Username = "cliente2", Password = "cliente223", Role = "Cliente" }
        };

        public static IReadOnlyList<AppUser> Users => _users.AsReadOnly();

        public static void Add(AppUser u) => _users.Add(u);

        public static void Update(AppUser u)
        {
            var idx = _users.FindIndex(x => x.Username == u.Username);
            if (idx >= 0) _users[idx] = u;
        }

        public static void Remove(string username)
        {
            var u = _users.FirstOrDefault(x => x.Username == username);
            if (u != null) _users.Remove(u);
        }

        public static AppUser? Authenticate(string username, string password)
            => _users.FirstOrDefault(x => x.Username == username && x.Password == password);

        public static int CountUsers() => _users.Count;

        public static IReadOnlyList<AppUser> GetByRole(string role) => _users.Where(u => u.Role == role).ToList().AsReadOnly();
    }
}
