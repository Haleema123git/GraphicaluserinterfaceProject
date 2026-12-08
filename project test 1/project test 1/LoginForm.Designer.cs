namespace project_test_1
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            this.loginPanel = new System.Windows.Forms.Panel();
            this.heading = new System.Windows.Forms.Label();
            this.lblrole = new System.Windows.Forms.Label();
            this.role = new System.Windows.Forms.ComboBox();
            this.lbluser = new System.Windows.Forms.Label();
            this.user = new System.Windows.Forms.TextBox();
            this.lblpassword = new System.Windows.Forms.Label();
            this.password = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnRegister = new System.Windows.Forms.Button();

            this.SuspendLayout();
            this.loginPanel.Name = "loginPanel";
            this.loginPanel.Location = new System.Drawing.Point(60, 35);
            this.loginPanel.Size = new System.Drawing.Size(420, 320);
            this.loginPanel.BackColor = System.Drawing.Color.White;
            this.heading.Name = "heading";
            this.heading.Location = new System.Drawing.Point(25, 20);
            this.heading.Size = new System.Drawing.Size(370, 48);
            this.heading.Text = "PERFUME | Sign in";
            this.heading.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.heading.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblrole.Name = "lblrole";
            this.lblrole.Location = new System.Drawing.Point(25, 83);
            this.lblrole.Size = new System.Drawing.Size(110, 28);
            this.lblrole.Text = "Role";
            this.role.Name = "role";
            this.role.Location = new System.Drawing.Point(140, 80);
            this.role.Size = new System.Drawing.Size(240, 30);
            this.role.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.role.SelectedIndexChanged += new System.EventHandler(this.role_SelectedIndexChanged);
            this.role.Items.AddRange(new object[] { "Manager", "Employee", "Customer" });
            this.lbluser.Name = "lbluser";
            this.lbluser.Location = new System.Drawing.Point(25, 128);
            this.lbluser.Size = new System.Drawing.Size(110, 28);
            this.lbluser.Text = "Username";
            this.user.Name = "user";
            this.user.Location = new System.Drawing.Point(140, 125);
            this.user.Size = new System.Drawing.Size(240, 30);
            this.lblpassword.Name = "lblpassword";
            this.lblpassword.Location = new System.Drawing.Point(25, 173);
            this.lblpassword.Size = new System.Drawing.Size(110, 28);
            this.lblpassword.Text = "Password";
            this.password.Name = "password";
            this.password.Location = new System.Drawing.Point(140, 170);
            this.password.Size = new System.Drawing.Size(240, 30);
            this.password.UseSystemPasswordChar = true;
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Location = new System.Drawing.Point(140, 225);
            this.btnLogin.Size = new System.Drawing.Size(115, 40);
            this.btnLogin.Text = "Login";
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Location = new System.Drawing.Point(265, 225);
            this.btnRegister.Size = new System.Drawing.Size(115, 40);
            this.btnRegister.Text = "Register";
            this.btnRegister.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnRegister.ForeColor = System.Drawing.Color.White;
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Enabled = false;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            this.Controls.Add(this.loginPanel);
            this.loginPanel.Controls.Add(this.heading);
            this.loginPanel.Controls.Add(this.lblrole);
            this.loginPanel.Controls.Add(this.role);
            this.loginPanel.Controls.Add(this.lbluser);
            this.loginPanel.Controls.Add(this.user);
            this.loginPanel.Controls.Add(this.lblpassword);
            this.loginPanel.Controls.Add(this.password);
            this.loginPanel.Controls.Add(this.btnLogin);
            this.loginPanel.Controls.Add(this.btnRegister);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.BackColor = System.Drawing.Color.White;
            this.Name = "LoginForm";
            this.ClientSize = new System.Drawing.Size(540, 390);
            this.Text = "Perfume Management System - Login";
            this.MinimumSize = new System.Drawing.Size(480, 380);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.AcceptButton = this.btnLogin;
            this.Resize += new System.EventHandler(this.LoginForm_Resize);

            this.ResumeLayout(false);
        }
        internal System.Windows.Forms.Panel loginPanel;
        internal System.Windows.Forms.Label heading;
        internal System.Windows.Forms.Label lblrole;
        internal System.Windows.Forms.ComboBox role;
        internal System.Windows.Forms.Label lbluser;
        internal System.Windows.Forms.TextBox user;
        internal System.Windows.Forms.Label lblpassword;
        internal System.Windows.Forms.TextBox password;
        internal System.Windows.Forms.Button btnLogin;
        internal System.Windows.Forms.Button btnRegister;
    }
}
