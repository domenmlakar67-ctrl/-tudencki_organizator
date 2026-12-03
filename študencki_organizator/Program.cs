using študencki_organizator.Services;

namespace študencki_organizator
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            JsonStorage storage = new();
            UserService userService = new(storage);
            Application.Run(new LoginForm(userService));
        }
    }
}