using Microsoft.VisualBasic.ApplicationServices;
using ProjeKutuphane.Forms;
using ProjeKutuphane.Manager;
using ProjeKutuphane.Models;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ProjeKutuphane
{
    public partial class FrmMain : Form
    {
        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(
            int nLeftRect,
            int nTopRect,
            int nRightRect,
            int nBottomRect,
            int nWidthEllipse,
            int nHeightEllipse
            );
        public FrmMain()
        {
            InitializeComponent();


            Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 15, 15));
        }
        private void FrmMain_Load(object sender, EventArgs e)
        {
            ActivateDashboard();
            //MessageBox.Show(SessionManager.CurrentUser.KullaniciID.ToString());
            //FrmLogin frmLogin = new FrmLogin();
            //frmLogin.ShowDialog();
        }
        /// <summary>
        /// Ana menüdeki butonlara pasif görünüm, gönderilen butona aktif görünüm uygular.
        /// </summary>
        /// <param name="button">Aktif olacak buton</param>
        private void ApplyActiveMenuButton(Button button)
        {
            Color activeColor = Color.FromArgb(31, 27, 48);
            Color btnColor = Color.FromArgb(26, 23, 0);
            //btnX.BackColor = btnColor;

            //button.BackColor = activeColor;
        }

        public Button _lastSelectedButton;
        public void ChangeSelectedButton(Button clickedButton)
        {
            clickedButton.BackColor = Color.FromArgb(54, 50, 74);
            if (_lastSelectedButton != null && _lastSelectedButton != clickedButton)
            {
                _lastSelectedButton.BackColor = Color.FromArgb(41, 37, 55);
            }
            _lastSelectedButton = clickedButton;
        }
        public void ActivateDashboard()
        {
            FrmDashboard frmDashboard = new FrmDashboard();
            FormOlustur(frmDashboard);
            pnlFormContainer.Controls.Clear();
            pnlFormContainer.Controls.Add(frmDashboard);
            frmDashboard.Show();
            ChangeSelectedButton(btnMainPage);
        }


        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        /// <summary>
        /// Form oluþturken özellik ekleniyor
        /// </summary>
        /// <param name="form"></param>
        public void FormOlustur(Form form)
        {
            form.Dock = DockStyle.Fill;
            form.TopLevel = false;
            form.TopMost = false;
            form.FormBorderStyle = FormBorderStyle.None;
        }


        private void button1_Click_1(object sender, EventArgs e)
        {
            ChangeSelectedButton(sender as Button);
        }

        private void btnMainPage_Click(object sender, EventArgs e)
        {
            //Açýlýþta yapýlan iþlemin aynýsý olacaðý için metod çaðýrýldý
            ActivateDashboard();
            //btnMainPage.PerformClick();
        }
        private void btnListBooks_Click(object sender, EventArgs e)
        {
            pnlFormContainer.Controls.Clear();
            FrmKitap frmKitap = new FrmKitap();
            //{ Dock = DockStyle.Fill, TopLevel = false, TopMost = true, FormBorderStyle = FormBorderStyle.None };
            FormOlustur(frmKitap); // her form çaðýrýldýðýnda form özelliklerini ayarlar
            pnlFormContainer.Controls.Clear();
            pnlFormContainer.Controls.Add(frmKitap);
            frmKitap.Show();
            ChangeSelectedButton(sender as Button);
        }


        private void btnCategoriList_Click(object sender, EventArgs e)
        {
            pnlFormContainer.Controls.Clear();
            FrmCategory frmCategory = new FrmCategory();
            FormOlustur(frmCategory);
            pnlFormContainer.Controls.Clear();
            pnlFormContainer.Controls.Add(frmCategory);
            frmCategory.Show();
            ChangeSelectedButton(sender as Button);
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnAuthor_Click(object sender, EventArgs e)
        {
            pnlFormContainer.Controls.Clear();
            FrmYazar frmYazar = new FrmYazar();
            FormOlustur(frmYazar);
            pnlFormContainer.Controls.Clear();
            pnlFormContainer.Controls.Add(frmYazar);
            frmYazar.Show();
            ChangeSelectedButton(sender as Button);
        }

        private void btnUserPage_Click(object sender, EventArgs e)
        {
            pnlFormContainer.Controls.Clear();
            FrmKullanici frmKullanici = new FrmKullanici();
            FormOlustur(frmKullanici);
            pnlFormContainer.Controls.Clear();
            pnlFormContainer.Controls.Add(frmKullanici);
            frmKullanici.Show();
            ChangeSelectedButton(sender as Button);
        }
    }
}
