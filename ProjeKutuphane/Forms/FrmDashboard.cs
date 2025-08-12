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
    public partial class FrmDashboard : Form
    {
        public FrmDashboard()
        {
            InitializeComponent();
        }

        private void FrmDashboard_Load(object sender, EventArgs e)
        {

            // Bu sayfa sadece görsel amaçlı eklendi

            KitapRepository kitapRepository = new KitapRepository();
            var kitaplar = kitapRepository.GetMostExpensiveBooks(3);

            lblKitapAdi1.Text = kitaplar[0].KitapAdi;
            lblKitapAdi2.Text = kitaplar[1].KitapAdi;
            lblKitapAdi3.Text = kitaplar[2].KitapAdi;
            
            lblFiyat1.Text = kitaplar[0].Fiyat.ToString();
            lblFiyat2.Text = kitaplar[1].Fiyat.ToString();
            lblFiyat3.Text = kitaplar[2].Fiyat.ToString();

            picKapak1.ImageLocation = kitaplar[0].KapakResmi.ToString();
            picKapak2.ImageLocation = kitaplar[1].KapakResmi.ToString();
            picKapak3.ImageLocation = kitaplar[2].KapakResmi.ToString();

        }
    }
}
