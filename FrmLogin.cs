using System;
using System.Windows.Forms;
using EczaneOtomasyonu.Business.Concrete;
using EczaneOtomasyonu.DataAccess.Repositories;
using EczaneOtomasyonu.Entities.Concrete;

namespace EczaneOtomasyonu.DesktopUI
{
    public partial class FrmLogin : Form
    {
        // Kapı Görevlisini Çağır
        KullaniciManager _manager = new KullaniciManager(new GenericRepository<Kullanicilar>());

        public FrmLogin()
        {
            InitializeComponent();
        }

        // 1. GİRİŞ BUTONU
        private void btnGiris_Click(object sender, EventArgs e)
        {
            string kadi = txtKadi.Text.Trim();
            string sifre = txtSifre.Text.Trim();

            if (string.IsNullOrEmpty(kadi) || string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show("Lütfen bilgileri doldurunuz.");
                return;
            }

            // Veritabanından Sorgula
            var kullanici = _manager.GirisYap(kadi, sifre);

            if (kullanici != null)
            {
                // BAŞARILI!
                // Burada "Session" dediğimiz hafızaya alabiliriz (İleride lazım olacak)
                Oturum.AktifKullanici = kullanici;
                MessageBox.Show($"Hoşgeldin, {kullanici.Ad} {kullanici.Soyad}!");

                // Ana Menüyü Aç
                FrmAnaMenu anaMenu = new FrmAnaMenu();
                anaMenu.Show();

                // Login ekranını gizle (Kapatma, kapatırsan program biter)
                this.Hide();
            }
            else
            {
                MessageBox.Show("Hatalı Kullanıcı Adı veya Şifre!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 2. ÇIKIŞ BUTONU (X)
        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit(); // Komple kapat
        }

        // (Opsiyonel) Enter Tuşuyla Giriş
        private void txtSifre_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) btnGiris.PerformClick();
        }
    }
}