using System;
using System.Windows.Forms;
using EczaneOtomasyonu.Business.Concrete;
using EczaneOtomasyonu.DataAccess.Repositories;
using EczaneOtomasyonu.Entities.Concrete;

namespace EczaneOtomasyonu.DesktopUI
{
    public partial class FrmAyarlar : Form
    {
        AyarManager _ayarManager = new AyarManager(new GenericRepository<SistemAyarlari>());

        // DEĞİŞİKLİK 1: Ayar nesnesini burada global tutuyoruz
        SistemAyarlari _aktifAyar;

        public FrmAyarlar()
        {
            InitializeComponent();
        }

        private void FrmAyarlar_Load(object sender, EventArgs e)
        {
            AyarlariGetir();
        }

        void AyarlariGetir()
        {
            try
            {
                // DEĞİŞİKLİK 2: Veriyi çekip global değişkene atıyoruz
                _aktifAyar = _ayarManager.Getir();

                if (_aktifAyar != null)
                {
                    txtFirmaAdi.Text = _aktifAyar.FirmaAdi;
                    txtTelefon.Text = _aktifAyar.Telefon;
                    txtAdres.Text = _aktifAyar.Adres;
                    txtVergiNo.Text = _aktifAyar.VergiNo;
                }
                else
                {
                    // Eğer veritabanı boşsa yeni bir tane oluşturup hafızaya alalım
                    _aktifAyar = new SistemAyarlari();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veri çekilemedi: " + ex.Message);
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                // DEĞİŞİKLİK 3: "new SistemAyarlari()" YAPMIYORUZ!
                // Mevcut olan _aktifAyar'ın içini dolduruyoruz.

                _aktifAyar.FirmaAdi = txtFirmaAdi.Text;
                _aktifAyar.Telefon = txtTelefon.Text;
                _aktifAyar.Adres = txtAdres.Text;
                _aktifAyar.VergiNo = txtVergiNo.Text;

                if (_aktifAyar.AyarId == 0)
                {
                    _ayarManager.TAdd(_aktifAyar); // ID yoksa Ekle
                }
                else
                {
                    _ayarManager.TUpdate(_aktifAyar); // Varsa Güncelle (Artık çakışmaz)
                }

                MessageBox.Show("Ayarlar Güncellendi! ✅");

                // Kaydettikten sonra ID'si oluştuğu için tekrar çekmeye gerek yok, 
                // _aktifAyar zaten güncel.
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme Hatası: " + ex.Message);
            }
        }

        private void btnYedekle_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Yedekleme fonksiyonu yakında!");
        }
    }
}