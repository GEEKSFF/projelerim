using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting; // Grafik Kütüphanesi
using EczaneOtomasyonu.Business.Concrete;
using EczaneOtomasyonu.DataAccess.Repositories;
using EczaneOtomasyonu.Entities.Concrete;

namespace EczaneOtomasyonu.DesktopUI
{
    public partial class FrmRaporlar : Form
    {
        // Analiz için tüm verilere ihtiyacımız var
        SatisDetayManager _detayManager = new SatisDetayManager(new GenericRepository<SatisDetaylari>());
        IlacManager _ilacManager = new IlacManager(new EczaneOtomasyonu.DataAccess.EntityFramework.EfIlaclarDal());
        GenericManager<Kategoriler> _katManager = new GenericManager<Kategoriler>(new GenericRepository<Kategoriler>());

        public FrmRaporlar()
        {
            InitializeComponent();
        }

        private void FrmRaporlar_Load(object sender, EventArgs e)
        {
            RaporlariGetir();
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            RaporlariGetir();
        }

        // --- ANA RAPORLAMA MOTORU ---
        private void RaporlariGetir()
        {
            // 1. Verileri Çek (Hafızaya Al)
            var satisDetaylari = _detayManager.TGetList();
            var ilaclar = _ilacManager.TGetList();
            var kategoriler = _katManager.TGetList();

            // Eğer satış yoksa boşuna hesaplama yapma
            if (satisDetaylari.Count == 0) return;

            // --- GRAFİK 1: KATEGORİ CİROSU (PASTA) ---
            // Hangi kategoriden kaç paralık satış yaptık?
            var kategoriCiro = from d in satisDetaylari
                               join i in ilaclar on d.IlacId equals i.IlacId
                               join k in kategoriler on i.KategoriId equals k.KategoriId
                               group d by k.KategoriAdi into g
                               select new
                               {
                                   Kategori = g.Key,
                                   ToplamTutar = g.Sum(x => x.ToplamFiyat)
                               };

            chartKategori.Series[0].Points.Clear();
            foreach (var item in kategoriCiro)
            {
                // Grafiğe Nokta Ekle (X: Kategori Adı, Y: Para)
                chartKategori.Series[0].Points.AddXY(item.Kategori, item.ToplamTutar);
            }
            chartKategori.Series[0].IsValueShownAsLabel = true; // Üstüne rakam yaz


            // --- GRAFİK 2: EN ÇOK SATAN 5 ÜRÜN (SÜTUN) ---
            // Hangi ilaçtan kaç ADET sattık?
            var topUrunler = from d in satisDetaylari
                             join i in ilaclar on d.IlacId equals i.IlacId
                             group d by i.IlacAdi into g
                             orderby g.Sum(x => x.Adet) descending // En çoktan aza sırala
                             select new
                             {
                                 UrunAdi = g.Key,
                                 Adet = g.Sum(x => x.Adet)
                             };

            chartUrunler.Series[0].Points.Clear();
            // Sadece ilk 5 tanesini al (Take 5)
            foreach (var item in topUrunler.Take(5))
            {
                chartUrunler.Series[0].Points.AddXY(item.UrunAdi, item.Adet);
            }
            chartUrunler.Series[0].IsValueShownAsLabel = true;
        }
    }
}