namespace študencki_organizator
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            SuspendLayout();

            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Theme.Background;
            ClientSize = new Size(900, 600);
            MinimumSize = new Size(800, 520);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Prijava - Študentski organizator";

            ResumeLayout(false);
        }
    }
}
