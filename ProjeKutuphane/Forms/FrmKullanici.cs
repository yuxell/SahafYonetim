using ProjeKutuphane.Manager;
using ProjeKutuphane.Models;
using ProjeKutuphane.Repositories;
using ProjeKutuphane.Utilities;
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
    public partial class FrmKullanici : Form
    {
        KullaniciRepository kullaniciRepository = new KullaniciRepository();

        public FrmKullanici()
        {
            InitializeComponent();
        }
        private void FrmKullanici_Load(object sender, EventArgs e)
        {
            txtUsername.Text = SessionManager.CurrentUser.KullaniciAdi;
            txtOldPassword.PasswordChar = '●';
            txtPassword.PasswordChar = '●';
            txtPasswordConfirm.PasswordChar = '●';
        }
        /// <summary>
        /// Kullanıcı şifre güneclleme işlemleri<br>Gerekli şifre kontolleri yapıldıktan sonra kayıt güncelleniyor</br>
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text == txtPasswordConfirm.Text && txtPassword.Text !="" && txtPassword.Text !=null)
            {
                var userToUpdate = kullaniciRepository.CheckUser(txtOldPassword.Text, txtUsername.Text);
                if (userToUpdate != null)
                {
                    SessionManager.CurrentUser = userToUpdate;

                    Kullanici kullanici = new Kullanici { 
                                                        KullaniciID = SessionManager.CurrentUser.KullaniciID,
                                                        KullaniciAdi = txtUsername.Text, Sifre = Hasher.Md5Hash(txtPassword.Text) };
                    Result result = kullaniciRepository.Guncelle(kullanici);

                    if (result.Success)
                    {
                        MessageBox.Show(result.Message);
                    }
                    else MessageBox.Show(result.Message);
                }
                else
                    MessageBox.Show("Eski şifre hatalı ya da boş!");
            }
            else
                MessageBox.Show("Yeni şifreler eşleşmiyor ya da boş bırakılamaz!");
        }
        /// <summary>
        /// Şifreleri görünür ya da gizlenmiş yapar
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void checkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (checkShowPassword.Checked)
            {
                txtOldPassword.PasswordChar = '\0';
                txtPassword.PasswordChar = '\0';
                txtPasswordConfirm.PasswordChar = '\0';
            }
            else
            {
                txtOldPassword.PasswordChar = '●';
                txtPassword.PasswordChar = '●';
                txtPasswordConfirm.PasswordChar = '●';
            }
        }
    }

}
