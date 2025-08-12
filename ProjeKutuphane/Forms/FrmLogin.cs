using ProjeKutuphane.Manager;
using ProjeKutuphane.Models;
using ProjeKutuphane.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjeKutuphane.Forms
{
    public partial class FrmLogin : Form
    {
        KullaniciRepository kullaniciRepository = new KullaniciRepository();
        public FrmLogin()
        {
            InitializeComponent();
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnEnter_Click(object sender, EventArgs e)
        {
            var enteredUser = kullaniciRepository.CheckUser(txtPassword.Text, txtUserName.Text);
            // Kullanıcı kontrolu yapılıyor
            if (enteredUser != null) {
                SessionManager.CurrentUser = enteredUser;
                FrmMain frmMain = new FrmMain();
                frmMain.Show();
                this.Hide();   
            }
            else
                MessageBox.Show("Kullanıcı Adı veya Şifre yanlış!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUserName.Text = "";
            txtPassword.Text = "";
        }

        private void checkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (checkShowPassword.Checked)
                txtPassword.PasswordChar = '\0';
            else txtPassword.PasswordChar = '●';
        }

        private void lblRegister_Click(object sender, EventArgs e)
        {
            FrmRegister frmRegister = new FrmRegister();
            frmRegister.ShowDialog();
        }
    }
}
