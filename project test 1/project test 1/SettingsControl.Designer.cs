namespace project_test_1
{
    partial class SettingsControl
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblInfo = new System.Windows.Forms.Label();
            this.btnLog = new System.Windows.Forms.Button();

            this.SuspendLayout();
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Location = new System.Drawing.Point(24, 18);
            this.lblTitle.Size = new System.Drawing.Size(900, 50);
            this.lblTitle.Text = "Settings";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Location = new System.Drawing.Point(24, 85);
            this.lblInfo.Size = new System.Drawing.Size(900, 115);
            this.lblInfo.Text = "Account information";
            this.btnLog.Name = "btnLog";
            this.btnLog.Location = new System.Drawing.Point(24, 210);
            this.btnLog.Size = new System.Drawing.Size(190, 40);
            this.btnLog.Text = "Open error log";
            this.btnLog.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnLog.ForeColor = System.Drawing.Color.White;
            this.btnLog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLog.UseVisualStyleBackColor = false;
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.btnLog);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.Name = "SettingsControl";
            this.Size = new System.Drawing.Size(950, 640);

            this.ResumeLayout(false);
        }
        internal System.Windows.Forms.Label lblTitle;
        internal System.Windows.Forms.Label lblInfo;
        internal System.Windows.Forms.Button btnLog;
    }
}
