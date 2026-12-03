using System.Text.Json;

namespace študencki_organizator.Services
{
    public sealed class JsonStorage
    {
        private readonly JsonSerializerOptions options = new()
        {
            WriteIndented = true
        };

        private readonly string folder;

        public JsonStorage()
        {
            folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "StudentskiOrganizator");
            Directory.CreateDirectory(folder);
        }

        public async Task<List<T>> LoadAsync<T>(string fileName)
        {
            string path = Path.Combine(folder, fileName);
            if (!File.Exists(path))
                return new List<T>();

            await using FileStream stream = File.OpenRead(path);
            return await JsonSerializer.DeserializeAsync<List<T>>(stream, options) ?? new List<T>();
        }

        public async Task SaveAsync<T>(string fileName, IEnumerable<T> items)
        {
            string path = Path.Combine(folder, fileName);
            await using FileStream stream = File.Create(path);
            await JsonSerializer.SerializeAsync(stream, items.ToList(), options);
        }
    }
}
