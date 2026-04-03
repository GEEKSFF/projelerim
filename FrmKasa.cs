using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing; // Renklendirme için lazım
using System.Linq;
using System.Windows.Forms;
using EczaneOtomasyonu.Business.Concrete;
using EczaneOtomasyonu.DataAccess.EntityFramework;
using EczaneOtomasyonu.DataAccess.Repositories;
using EczaneOtomasyonu.Entities.Concrete;

namespace EczaneOtomasyonu.DesktopUI
{
    public partial class FrmKasa : Form
    {
        // Yöneticiler (Hem Satışa Hem Gidere bakacağız)
        SatisManager _satisManager = new SatisManager(new GenericRepository<Satislar>());
        GiderManager _giderManager = new GiderManager(new GenericRepository<Giderler>());

        public FrmKasa()
        {
            InitializeComponent();
        }

        // 1. SAYFA YÜKLENİNCE
        private void FrmKasa_Load(object sender, EventArgs e)
        {
            KasaHareketleriniGetir();
            GiderTurleriniDoldur();
        }

        // --- COMBOBOX DOLDUR ---
        void GiderTurleriniDoldur()
        {
            cmbGiderTuru.Items.Clear();
            cmbGiderTuru.Items.AddRange(new object[] { "Kira", "Fatura (Elektrik/Su)", "Personel Maaş", "Yemek", "Temizlik", "Diğer" });
            cmbGiderTuru.SelectedIndex = 0;
        }

        // --- ANA MOTOR: HAREKETLERİ BİRLEŞTİR VE LİSTELE ---
        void KasaHareketleriniGetir()
        {
            // A. Verileri Çek
            var satislar = _satisManager.TGetList();
            var giderler = _giderManager.TGetList();

            // B. Geçici Bir Liste Oluştur (Anonim Liste)
            // Satışları ve Giderleri ortak bir formatta birleştiriyoruz.
            var kasaListesi = new List<KasaHareketModel>();

            // Satışları Ekle (+)
            foreach (var s in satislar)
            {
                kasaListesi.Add(new KasaHareketModel
                {
                    Tarih = s.SatisTarihi.Value,
                    IslemTuru = "Satış Geliri",
                    Aciklama = "Fiş No: " + s.SatisId,
                    Giris = s.ToplamTutar,
                    Cikis = 0
                });
            }

            // Giderleri Ekle (-)
            foreach (var g in giderler)
            {
                // DateOnly'i DateTime'a çeviriyoruz ki listeye girsin
                DateTime giderTarihi = g.Tarih.HasValue ? g.Tarih.Value.ToDateTime(TimeOnly.MinValue) : DateTime.Now;

                kasaListesi.Add(new KasaHareketModel
                {
                    Tarih = giderTarihi,
                    IslemTuru = "Gider (" + g.GiderTuru + ")",
                    Aciklama = g.Aciklama,
                    Giris = 0,
                    Cikis = g.Tutar
                });
            }

            // C. Tarihe Göre Sırala (En yeni en üstte) ve Listele
            var siraliListe = kasaListesi.OrderByDescending(x => x.Tarih).ToList();
            gridKasa.DataSource = siraliListe;

            // D. Hesaplamaları Yap
            decimal toplamGiris = kasaListesi.Sum(x => x.Giris);
            decimal toplamCikis = kasaListesi.Sum(x => x.Cikis);
            decimal netKasa = toplamGiris - toplamCikis;

            lblGunlukSatis.Text = $"TOPLAM GİRİŞ: {toplamGiris:C2}";
            lblGunlukSatis.ForeColor = Color.Green;

            lblGunlukGider.Text = $"TOPLAM ÇIKIŞ: {toplamCikis:C2}";
            lblGunlukGider.ForeColor = Color.Red;

            lblToplamBakiye.Text = $"{netKasa:C2}";
            lblToplamBakiye.ForeColor = netKasa >= 0 ? Color.DarkGreen : Color.DarkRed; // Eksiye düşerse kırmızı olsun

            GridMakyaj();
        }

        // --- GÖRSELLİK AYARLARI ---
        void GridMakyaj()
        {
            gridKasa.Columns["Giris"].DefaultCellStyle.Format = "C2";
            gridKasa.Columns["Cikis"].DefaultCellStyle.Format = "C2";
            gridKasa.Columns["Giris"].DefaultCellStyle.ForeColor = Color.Green;
            gridKasa.Columns["Cikis"].DefaultCellStyle.ForeColor = Color.Red;
            gridKasa.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // 2. GİDER EKLEME BUTONU
        private void btnGiderEkle_Click(object sender, EventArgs e)
        {
            if (numGiderTutar.Value <= 0)
            {
                MessageBox.Show("Tutar 0'dan büyük olmalı!");
                return;
            }

            Giderler yeniGider = new Giderler();
            yeniGider.GiderTuru = cmbGiderTuru.Text;
            yeniGider.Tutar = numGiderTutar.Value;
            yeniGider.Aciklama = txtGiderAciklama.Text;

            // .NET 8 DateOnly Ayarı
            yeniGider.Tarih = DateOnly.FromDateTime(DateTime.Now);

            _giderManager.TAdd(yeniGider);

            MessageBox.Show("Gider Kaydedildi. Kasadan düşüldü.");

            // Temizlik ve Yenileme
            txtGiderAciklama.Clear();
            numGiderTutar.Value = 0;
            KasaHareketleriniGetir(); // Listeyi güncelle
        }
    }

    // --- YARDIMCI SINIF (Sadece bu formda kullanmak için) ---
    // Bu sınıf veritabanında yok, sadece ekranda listeyi birleştirmek için uydurduk.
    public class KasaHareketModel
    {
        public DateTime Tarih { get; set; }
        public string IslemTuru { get; set; }
        public string Aciklama { get; set; }
        public decimal Giris { get; set; }
        public decimal Cikis { get; set; }
    }
}