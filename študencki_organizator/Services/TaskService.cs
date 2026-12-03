using študencki_organizator.Models;

namespace študencki_organizator.Services
{
    public sealed class TaskService
    {
        private const string FileName = "tasks.json";
        private readonly JsonStorage storage;
        private readonly List<TaskItem> tasks = new();

        public TaskService(JsonStorage storage)
        {
            this.storage = storage;
        }

        public IReadOnlyList<TaskItem> Tasks => tasks;

        public async Task LoadAsync()
        {
            tasks.Clear();
            tasks.AddRange(await storage.LoadAsync<TaskItem>(FileName));

            if (tasks.Count == 0)
            {
                tasks.Add(new TaskItem
                {
                    Title = "Oddati seminarsko nalogo",
                    Subject = "Programiranje",
                    Description = "Zaključiti uvod in praktični primer.",
                    DueDate = DateTime.Today.AddDays(3),
                    Priority = TaskPriority.Visoka
                });
                tasks.Add(new TaskItem
                {
                    Title = "Priprava na izpit",
                    Subject = "Matematika",
                    DueDate = DateTime.Today.AddDays(6),
                    Priority = TaskPriority.Srednja
                });
                tasks.Add(new TaskItem
                {
                    Title = "Posodobiti zapiske",
                    Subject = "Statistika",
                    DueDate = DateTime.Today.AddDays(-1),
                    IsCompleted = true,
                    Priority = TaskPriority.Nizka
                });
            }
        }

        public async Task AddAsync(TaskItem task)
        {
            tasks.Add(task);
            await SaveAsync();
        }

        public async Task UpdateAsync()
        {
            await SaveAsync();
        }

        public async Task DeleteAsync(TaskItem task)
        {
            tasks.Remove(task);
            await SaveAsync();
        }

        public IReadOnlyList<TaskItem> Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return tasks;

            return tasks.Where(task =>
                task.Title.Contains(query, StringComparison.CurrentCultureIgnoreCase) ||
                task.Subject.Contains(query, StringComparison.CurrentCultureIgnoreCase)).ToList();
        }

        private Task SaveAsync()
        {
            return storage.SaveAsync(FileName, tasks);
        }
    }
}
