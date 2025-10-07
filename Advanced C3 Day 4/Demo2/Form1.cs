namespace Demo2
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            this.Text = "login form";
            Button b1 = new Button() { Text = "show" };
            b1.Width = 100;
            b1.Height = 50;
            Controls.Add(b1);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Username: {usertxt.Text}\nPassword: {passtxt.Text}");
            Close();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
