using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.Text;
using Project.Customer;
using project.Common;

namespace project_test_1
{
    public partial class LoginForm : Form
    {
        public string Role { get; private set; }
        public string UserName { get; private set; }
        public int CustomerId { get; private set; }
        static string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "accounts.txt");
        public LoginForm()
        {
            InitializeComponent();
            role.SelectedIndex = 0;
            CenterLogin();
        }
        private void LoginForm_Resize(object sender, EventArgs e) { CenterLogin(); }
        private void CenterLogin()
        {
            loginPanel.Left = Math.Max(0, (ClientSize.Width - loginPanel.Width) / 2);
            loginPanel.Top = Math.Max(0, (ClientSize.Height - loginPanel.Height) / 2);
        }
        private void role_SelectedIndexChanged(object sender, EventArgs e) { btnRegister.Enabled = role.Text == "Customer"; }
        private void btnLogin_Click(object sender, EventArgs e) { Execute(false); }
        private void btnRegister_Click(object sender, EventArgs e) { Execute(true); }
        static string Hash(string value, string salt) { using (var k = new Rfc2898DeriveBytes(value, Convert.FromBase64String(salt), 100000)) return Convert.ToBase64String(k.GetBytes(32)); }
        void Execute(bool register)
        {
            try
            {
                string name = user.Text.Trim(); string pass = password.Text;
                if (name.Length == 0 || pass.Length == 0 || name.IndexOfAny(new[] {'|','\r','\n'}) >= 0) { MessageBox.Show("Enter a valid username and password."); return; }
                if (role.Text != "Customer")
                {
                    if (name != role.Text.ToLowerInvariant() || pass != "1234") { MessageBox.Show("Incorrect login."); return; }
                }
                else
                {
                    string[] lines = File.Exists(path) ? File.ReadAllLines(path) : new string[0];
                    string[] account = null;
                    foreach (string line in lines) { string[] p = line.Split('|'); if (p.Length == 4 && string.Equals(p[0],name,StringComparison.OrdinalIgnoreCase)) { account = p; break; } }
                    if (register)
                    {
                        if (account != null) { MessageBox.Show("Username already exists."); return; }
                        if (pass.Length < 4) { MessageBox.Show("Use at least four characters."); return; }
                        var customers = new CustomerService(); int id = 1;
                        foreach (var c in customers.GetCustomers()) if (c.Id >= id) id = c.Id + 1;
                        byte[] bytes = new byte[16]; using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(bytes);
                        string salt = Convert.ToBase64String(bytes);
                        customers.AddCustomer(id,name);
                        File.AppendAllText(path, name + "|" + id + "|" + salt + "|" + Hash(pass,salt) + Environment.NewLine);
                        MessageBox.Show("Account created. Click Login."); return;
                    }
                    if (account == null || Hash(pass,account[2]) != account[3]) { MessageBox.Show("Incorrect login."); return; }
                    CustomerId = int.Parse(account[1]); name = account[0];
                    bool found = false;
                    CustomerService currentCustomers = new CustomerService();
                    foreach (var c in currentCustomers.GetCustomers())
                        if (c.Id == CustomerId && string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase)) found = true;
                    if (!found) { MessageBox.Show("This account is not linked to a customer in the SQL database. Use a new username or restore your matching customer records."); return; }
                }
                Role = role.Text; UserName = name; DialogResult = DialogResult.OK; Close();
            }
            catch (Exception ex) { ErrorLogger.Log(ex,"Login or registration"); MessageBox.Show("Unable to complete login. Check log.txt."); }
        }
    }
}
