using študencki_organizator.Services;

namespace študencki_organizator
{
    public partial class LoginForm : Form
    {
        private readonly UserService userService;

        public LoginForm(UserService userService)
        {
            InitializeComponent();
            this.userService = userService;
            BuildInterface();
        }

        private void BuildInterface()
        {
            Panel card = new()
            {
                Size = new Size(410, 500),
                BackColor = Theme.Panel
            };

            Label icon = new()
            {
                Text = "S",
                Font = new Font("Segoe UI", 23F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Theme.Primary,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(58, 58),
                Location = new Point(176, 32)
            };

            Label title = new()
            {
                Text = "Študentski organizator",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(326, 36),
                Location = new Point(42, 112)
            };

            Label subtitle = new()
            {
                Text = "Prijavi se v svoj račun",
                ForeColor = Theme.Muted,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(326, 24),
                Location = new Point(42, 148)
            };

            Label usernameLabel = new() { Text = "Uporabniško ime", Location = new Point(42, 172), Size = new Size(326, 20), Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            TextBox username = new() { Location = new Point(42, 196), Size = new Size(326, 42), BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 10F) };

            Label passwordLabel = new() { Text = "Geslo", Location = new Point(42, 268), Size = new Size(326, 20), Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            TextBox password = new() { Location = new Point(42, 292), Size = new Size(326, 42), BorderStyle = BorderStyle.FixedSingle, UseSystemPasswordChar = true, Font = new Font("Segoe UI", 10F) };

            Label demo = new() { Text = "Demo: student / geslo", ForeColor = Theme.Muted, Location = new Point(42, 344), Size = new Size(326, 20) };
            Label error = new() { ForeColor = Theme.Red, TextAlign = ContentAlignment.MiddleCenter, Location = new Point(42, 366), Size = new Size(326, 24) };

            Button login = new()
            {
                Text = "Prijava",
                BackColor = Theme.Primary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Size = new Size(326, 44),
                Location = new Point(42, 402)
            };
            login.FlatAppearance.BorderSize = 0;
            login.Click += async (_, _) =>
            {
                login.Enabled = false;
                bool valid = await userService.LoginAsync(username.Text, password.Text);
                login.Enabled = true;

                if (valid)
                {
                    Hide();
                    using MainForm main = new(new TaskService(new JsonStorage()));
                    main.ShowDialog();
                    Close();
                }
                else
                {
                    error.Text = "Napačno uporabniško ime ali geslo.";
                }
            };

            card.Controls.AddRange(new Control[] { icon, title, subtitle, usernameLabel, username, passwordLabel, password, demo, error, login });
            Controls.Add(card);

            Resize += (_, _) =>
            {
                card.Left = (ClientSize.Width - card.Width) / 2;
                card.Top = (ClientSize.Height - card.Height) / 2;
            };

            ResizeBegin += (_, _) => { };
            card.Left = (ClientSize.Width - card.Width) / 2;
            card.Top = (ClientSize.Height - card.Height) / 2;
        }
    }
}
