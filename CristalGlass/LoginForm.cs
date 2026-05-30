using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CristalGlass
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();

            this.AcceptButton = LoginButton;


        }

        private void LoginButton_Click(object sender, EventArgs e)
        {
            string usuario = nomeTextBox.Text;
            string senha = senhaTextBox.Text;


            if (usuario == "admin" && senha == "123")
            {
                PrincipalForm tela = new();
                tela.Show();
                this.Hide();
            }
            else if (senha == "theycallme")
            {
                System.Diagnostics.Process.Start(
                    new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = "https://youtu.be/EVCWnVx53_A?si=oYRKC3F5AnTRvjl0",
                        UseShellExecute = true
                    });
            }
        }


        private void LoginForm_Load(object sender, EventArgs e)
        {
            this.Text = "CristalGlass";
            this.BackColor = Color.FromArgb(24, 30, 54);

            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            nomeTextBox.BorderStyle = BorderStyle.None;
            senhaTextBox.BorderStyle = BorderStyle.None;

            nomeTextBox.Font = new Font("Segoe UI", 12);
            senhaTextBox.Font = new Font("Segoe UI", 12);

            senhaTextBox.PasswordChar = '●';

            LoginButton.FlatStyle = FlatStyle.Flat;
            LoginButton.FlatAppearance.BorderSize = 0;

            LoginButton.BackColor = Color.FromArgb(0, 192, 130);
            LoginButton.ForeColor = Color.White;

            LoginButton.Font = new Font(
                "Segoe UI",
                11,
                FontStyle.Bold);
        }

        private void LoginButton_MouseDown(
      object sender,
      MouseEventArgs e)
        {
            LoginButton.Size = new Size(
                LoginButton.Width - 2,
                LoginButton.Height - 2);
        }

        private void LoginButton_MouseUp(
            object sender,
            MouseEventArgs e)
        {
            LoginButton.Size = new Size(
                LoginButton.Width + 2,
                LoginButton.Height + 2);
        }

        private void LoginForm_Load_1(object sender, EventArgs e)
        {

        }
    }
}
