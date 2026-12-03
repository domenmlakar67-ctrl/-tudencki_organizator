using študencki_organizator.Models;
using študencki_organizator.Services;

namespace študencki_organizator
{
    public partial class MainForm : Form
    {
        private readonly TaskService taskService;
        private readonly FlowLayoutPanel taskList = new();
        private readonly TextBox searchBox = new();
        private readonly Label totalValue = new();
        private readonly Label completedValue = new();
        private readonly Label openValue = new();

        public MainForm(TaskService taskService)
        {
            InitializeComponent();
            this.taskService = taskService;
            BuildInterface();
            Load += MainForm_Load;
        }

        private async void MainForm_Load(object? sender, EventArgs e)
        {
            await taskService.LoadAsync();
            RefreshTaskList();
        }

        private void BuildInterface()
        {
            Panel topBar = new() { Dock = DockStyle.Top, Height = 82, BackColor = Theme.Panel };

            Label brandIcon = new() { Text = "S", Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = Color.White, BackColor = Theme.Primary, TextAlign = ContentAlignment.MiddleCenter, Size = new Size(42, 42), Location = new Point(24, 20) };
            Label brand = new() { Text = "Študentski organizator", Font = new Font("Segoe UI", 13F, FontStyle.Bold), Location = new Point(78, 27), AutoSize = true };

            Panel searchWrap = new() { Size = new Size(350, 42), BackColor = Theme.Background, Location = new Point(320, 20) };
            Label searchIcon = new() { Text = "⌕", Font = new Font("Segoe UI", 14F), ForeColor = Theme.Muted, TextAlign = ContentAlignment.MiddleCenter, Dock = DockStyle.Left, Width = 38 };
            searchBox.BorderStyle = BorderStyle.None;
            searchBox.BackColor = Theme.Background;
            searchBox.Font = new Font("Segoe UI", 10F);
            searchBox.Location = new Point(38, 10);
            searchBox.Size = new Size(305, 24);
            searchBox.TextChanged += (_, _) => RefreshTaskList();
            searchWrap.Controls.AddRange(new Control[] { searchIcon, searchBox });

            Label user = new() { Text = "ST", Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Theme.Primary, BackColor = Color.FromArgb(226, 232, 255), TextAlign = ContentAlignment.MiddleCenter, Size = new Size(42, 42), Anchor = AnchorStyles.Top | AnchorStyles.Right };
            topBar.Controls.AddRange(new Control[] { brandIcon, brand, searchWrap, user });
            topBar.Resize += (_, _) => user.Left = topBar.Width - 66;

            Panel content = new() { Dock = DockStyle.Fill, Padding = new Padding(24) };
            Panel taskColumn = new() { Dock = DockStyle.Fill, Padding = new Padding(0, 0, 24, 0) };

            Label heading = new() { Text = "Moji taski", Font = new Font("Segoe UI", 17F, FontStyle.Bold), Location = new Point(0, 4), Size = new Size(180, 34) };
            Button addButton = new() { Text = "+ Dodaj task", BackColor = Theme.Primary, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Size = new Size(120, 38), Anchor = AnchorStyles.Top | AnchorStyles.Right };
            addButton.FlatAppearance.BorderSize = 0;
            addButton.Click += async (_, _) =>
            {
                using TaskEditForm dialog = new();
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    await taskService.AddAsync(dialog.ResultTask);
                    RefreshTaskList();
                }
            };

            taskList.Location = new Point(0, 54);
            taskList.BackColor = Color.Transparent;
            taskList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            taskColumn.Controls.AddRange(new Control[] { taskList, heading, addButton });
            taskColumn.Resize += (_, _) =>
            {
                addButton.Left = taskColumn.Width - addButton.Width;
                taskList.Size = new Size(taskColumn.Width, taskColumn.Height - 54);
            };

            Panel stats = new() { Dock = DockStyle.Right, Width = 280, BackColor = Theme.Panel, Padding = new Padding(24) };
            Label statsTitle = new() { Text = "Statistika", Font = new Font("Segoe UI", 14F, FontStyle.Bold), Location = new Point(24, 24), Size = new Size(230, 32) };
            stats.Controls.Add(statsTitle);
            CreateStatCard(stats, "Vsi taski", totalValue, 76, Theme.Primary);
            CreateStatCard(stats, "Opravljeno", completedValue, 188, Theme.Green);
            CreateStatCard(stats, "Odprti", openValue, 300, Theme.Orange);

            content.Controls.Add(taskColumn);
            content.Controls.Add(stats);

            Controls.Add(content);
            Controls.Add(topBar);
        }

        private void CreateStatCard(Panel parent, string title, Label valueLabel, int top, Color accent)
        {
            Panel card = new() { Location = new Point(24, top), Size = new Size(232, 92), BackColor = Color.FromArgb(248, 249, 252) };
            Panel line = new() { Size = new Size(5, 92), BackColor = accent, Dock = DockStyle.Left };
            valueLabel.Text = "0";
            valueLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            valueLabel.ForeColor = accent;
            valueLabel.Location = new Point(20, 16);
            valueLabel.Size = new Size(70, 38);
            Label titleLabel = new() { Text = title, Font = new Font("Segoe UI", 9.5F), ForeColor = Theme.Muted, Location = new Point(20, 56), Size = new Size(190, 24) };
            card.Controls.AddRange(new Control[] { line, valueLabel, titleLabel });
            parent.Controls.Add(card);
        }

        private void RefreshTaskList()
        {
            taskList.Controls.Clear();

            foreach (TaskItem task in taskService.Search(searchBox.Text))
                taskList.Controls.Add(CreateTaskCard(task));

            int completed = taskService.Tasks.Count(task => task.IsCompleted);
            totalValue.Text = taskService.Tasks.Count.ToString();
            completedValue.Text = completed.ToString();
            openValue.Text = (taskService.Tasks.Count - completed).ToString();
        }

        private Panel CreateTaskCard(TaskItem task)
        {
            Panel card = new() { Size = new Size(taskList.Width - 24, 82), BackColor = Theme.Panel, Margin = new Padding(0, 0, 0, 12) };
            CheckBox check = new() { Location = new Point(18, 28), Size = new Size(24, 24), Checked = task.IsCompleted };
            Label title = new() { Text = task.Title, Font = new Font("Segoe UI", 10.5F, FontStyle.Bold), Location = new Point(58, 16), AutoSize = true };
            Label subject = new() { Text = task.Subject, BackColor = Color.FromArgb(237, 241, 255), ForeColor = Theme.Primary, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter, Location = new Point(58, 44), Size = new Size(120, 24) };
            Label due = new() { Text = task.DueDate.ToString("d. M. yyyy"), ForeColor = task.IsOverdue ? Theme.Red : task.IsCompleted ? Theme.Green : Theme.Muted, Font = new Font("Segoe UI", 9F), TextAlign = ContentAlignment.MiddleRight, Size = new Size(190, 24), Left = card.Width - 306, Top = 29 };

            Button edit = new() { Text = "Uredi", FlatStyle = FlatStyle.Flat, ForeColor = Theme.Primary, Size = new Size(64, 34), Left = card.Width - 112, Top = 24 };
            edit.FlatAppearance.BorderSize = 1;

            Button delete = new() { Text = "✕", BackColor = Color.FromArgb(255, 240, 240), ForeColor = Theme.Red, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Size = new Size(34, 34), Left = card.Width - 42, Top = 24 };
            delete.FlatAppearance.BorderSize = 0;

            check.CheckedChanged += async (_, _) =>
            {
                task.IsCompleted = check.Checked;
                await taskService.UpdateAsync();
                RefreshTaskList();
            };

            edit.Click += async (_, _) =>
            {
                using TaskEditForm dialog = new(task);
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    TaskItem edited = dialog.ResultTask;
                    task.Title = edited.Title;
                    task.Subject = edited.Subject;
                    task.Description = edited.Description;
                    task.DueDate = edited.DueDate;
                    task.Priority = edited.Priority;
                    await taskService.UpdateAsync();
                    RefreshTaskList();
                }
            };

            delete.Click += async (_, _) =>
            {
                DialogResult result = MessageBox.Show($"Ali želiš odstraniti task \"{task.Title}\"?", "Odstrani task", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    await taskService.DeleteAsync(task);
                    RefreshTaskList();
                }
            };

            card.Controls.AddRange(new Control[] { check, title, subject, due, edit, delete });
            return card;
        }
    }
}
