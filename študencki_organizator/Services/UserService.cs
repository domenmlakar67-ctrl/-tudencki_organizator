using študencki_organizator.Models;

namespace študencki_organizator.Services
{
    public sealed class UserService
    {
        private readonly JsonStorage storage;

        public UserService(JsonStorage storage)
        {
            this.storage = storage;
        }

        public async Task<bool> LoginAsync(string username, string password)
        {
            List<User> users = await storage.LoadAsync<User>("users.json");
            if (users.Count == 0)
            {
                users.Add(new User { Username = "student", Password = "geslo" });
                await storage.SaveAsync("users.json", users);
            }

            return users.Any(user =>
                user.Username.Equals(username.Trim(), StringComparison.OrdinalIgnoreCase) &&
                user.Password == password);
        }
    }
}
