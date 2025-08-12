using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ProjeKutuphane.Forms;
using ProjeKutuphane.Models;
using ProjeKutuphane.Repositories;
using ProjeKutuphane.Utilities;
using static System.Windows.Forms.DataFormats;

namespace ProjeKutuphane.Forms
{
    public partial class FrmRegister : Form
    {
        KullaniciRepository kullaniciRepository = new KullaniciRepository();
        public FrmRegister()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Kontroller doğru ise yeni kullanıcı kaydı yapar
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text == txtPasswordConfirm.Text && txtUserName.Text != "" && !txtUserName.Text.Contains(" ") && !txtPassword.Text.Contains(" "))
            {
                Kullanici kullanici = new Kullanici { KullaniciAdi = txtUserName.Text, Sifre = Hasher.Md5Hash(txtPassword.Text) };
                Result result = kullaniciRepository.Ekle(kullanici);
                if (result.Success)
                {
                    MessageBox.Show(result.Message);
                    var form1 = Application.OpenForms.OfType<FrmRegister>().FirstOrDefault();
                    if (form1 != null)
                    {
                        form1.Show();
                        this.Close();
                    }
                }
                else MessageBox.Show(result.Message);
            }
            else
                MessageBox.Show("Kullanıcı Adı veya Şifre yanlış!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        private void checkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (checkShowPassword.Checked)
            {
                txtPassword.PasswordChar = '\0';
                txtPasswordConfirm.PasswordChar = '\0';
            }
            else
            {
                txtPassword.PasswordChar = '●';
                txtPasswordConfirm.PasswordChar = '●';
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUserName.Text = "";
            txtPassword.Text = "";
            txtPasswordConfirm.Text = "";
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
