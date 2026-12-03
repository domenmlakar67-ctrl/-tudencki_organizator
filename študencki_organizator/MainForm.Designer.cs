namespace študencki_organizator
{
    partial class MainForm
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
            ClientSize = new Size(1180, 720);
            MinimumSize = new Size(980, 650);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Študentski organizator";

            ResumeLayout(false);
        }
    }
}
