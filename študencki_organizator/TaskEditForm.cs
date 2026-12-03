using študencki_organizator.Models;

namespace študencki_organizator
{
    public partial class TaskEditForm : Form
    {
        private readonly TextBox titleBox;
        private readonly TextBox subjectBox;
        private readonly TextBox descriptionBox;
        private readonly DateTimePicker duePicker;
        private readonly ComboBox priorityBox;

        public TaskItem ResultTask { get; private set; }

        public TaskEditForm(TaskItem? task = null)
        {
            InitializeComponent();
            Text = task == null ? "Nov task" : "Uredi task";

            TaskItem source = task ?? new TaskItem();
            ResultTask = new TaskItem
            {
                Id = source.Id,
                Title = source.Title,
                Subject = source.Subject,
                Description = source.Description,
                DueDate = source.DueDate,
                Priority = source.Priority,
                IsCompleted = source.IsCompleted
            };

            Label titleLabel = new() { Text = "Ime taska", Location = new Point(32, 24), AutoSize = true };
            titleBox = new() { Text = source.Title, Location = new Point(32, 48), Size = new Size(366, 28) };

            Label subjectLabel = new() { Text = "Predmet", Location = new Point(32, 86), AutoSize = true };
            subjectBox = new() { Text = source.Subject, Location = new Point(32, 110), Size = new Size(366, 28) };

            Label descriptionLabel = new() { Text = "Opis", Location = new Point(32, 148), AutoSize = true };
            descriptionBox = new() { Text = source.Description, Location = new Point(32, 172), Size = new Size(366, 60), Multiline = true };

            Label dueLabel = new() { Text = "Rok", Location = new Point(32, 242), AutoSize = true };
            duePicker = new() { Value = source.DueDate, Location = new Point(32, 266), Size = new Size(170, 28), Format = DateTimePickerFormat.Short };

            Label priorityLabel = new() { Text = "Prioriteta", Location = new Point(228, 242), AutoSize = true };
            priorityBox = new() { Location = new Point(228, 266), Size = new Size(170, 28), DropDownStyle = ComboBoxStyle.DropDownList };
            priorityBox.Items.AddRange(Enum.GetNames<TaskPriority>());
            priorityBox.SelectedItem = source.Priority.ToString();

            Button cancel = new() { Text = "Prekliči", DialogResult = DialogResult.Cancel, Location = new Point(178, 390), Size = new Size(100, 38), FlatStyle = FlatStyle.Flat };
            cancel.FlatAppearance.BorderSize = 1;

            Button save = new() { Text = "Shrani", DialogResult = DialogResult.OK, BackColor = Theme.Primary, ForeColor = Color.White, Location = new Point(298, 390), Size = new Size(100, 38), FlatStyle = FlatStyle.Flat };
            save.FlatAppearance.BorderSize = 0;

            Controls.AddRange(new Control[] { titleLabel, titleBox, subjectLabel, subjectBox, descriptionLabel, descriptionBox, dueLabel, duePicker, priorityLabel, priorityBox, cancel, save });

            AcceptButton = save;
            CancelButton = cancel;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (DialogResult == DialogResult.OK)
            {
                if (string.IsNullOrWhiteSpace(titleBox.Text))
                {
                    MessageBox.Show("Vnesi ime taska.", "Obvestilo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    e.Cancel = true;
                    return;
                }

                ResultTask.Title = titleBox.Text.Trim();
                ResultTask.Subject = subjectBox.Text.Trim();
                ResultTask.Description = descriptionBox.Text.Trim();
                ResultTask.DueDate = duePicker.Value.Date;
                ResultTask.Priority = Enum.Parse<TaskPriority>(priorityBox.SelectedItem?.ToString() ?? nameof(TaskPriority.Srednja));
            }

            base.OnFormClosing(e);
        }
    }
}
