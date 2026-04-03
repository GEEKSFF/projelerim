using System;
using System.Linq;
using System.Windows.Forms;
using EczaneOtomasyonu.Business.Concrete;
using EczaneOtomasyonu.DataAccess.EntityFramework;
using EczaneOtomasyonu.DataAccess.Repositories;
using EczaneOtomasyonu.Entities.Concrete;

namespace EczaneOtomasyonu.DesktopUI
{
    public partial class FrmDashboard : Form
    {
        // Yöneticileri Çağır
        SatisManager _satisManager = new SatisManager(new GenericRepository<Satislar>());
        IlacManager _ilacManager = new IlacManager(new EfIlaclarDal());
        GenericManager<StokPartileri> _stokManager = new GenericManager<StokPartileri>(new GenericRepository<StokPartileri>());
        HastaManager _hastaManager = new HastaManager(new GenericRepository<Hastalar>()); // Eğer EfHastalarDal yoksa Generic kullan

        public FrmDashboard()
        {
            InitializeComponent();
        }

        private void FrmDashboard_Load(object sender, EventArgs e)
        {
            OzetBilgileriGetir();
        }

        private void OzetBilgileriGetir()
        {
            // 1. GÜNLÜK CİRO HESAPLA
            // Bugünün tarihini al (Saat 00:00:00)
            var bugun = DateTime.Today.ToUniversalTime();

            // Tarihi bugünden büyük veya eşit olanları topla
            var gunlukSatis = _satisManager.TGetList()
                                .Where(x => x.SatisTarihi >= bugun)
                                .Sum(x => x.ToplamTutar);

            lblGunlukCiro.Text = gunlukSatis.ToString("C2");

            // 2. KRİTİK STOK SAYISI (20'den az olanlar)
            // İlaç bazlı değil, stok partisi bazlı bakıyoruz
            var kritikSayi = _stokManager.TGetList().Count(x => x.KalanAdet < 20);
            lblKritikStok.Text = kritikSayi.ToString() + " Parti";

            // 3. TOPLAM HASTA SAYISI
            var hastaSayisi = _hastaManager.TGetList().Count;
            lblToplamHasta.Text = hastaSayisi.ToString() + " Kişi";
        }
        // --- TAKVİM TARİHİ DEĞİŞİNCE ÇALIŞIR ---
        private void calGecmis_DateChanged(object sender, DateRangeEventArgs e)
        {
            GecmisCiroHesapla(e.Start); // Seçilen tarihi gönder
        }

        private void GecmisCiroHesapla(DateTime tarih)
        {
            // 1. O günün satışlarını filtrele
            var satislar = _satisManager.TGetList();

            var oGununSatislari = satislar
                .Where(x => x.SatisTarihi.HasValue &&
                            x.SatisTarihi.Value.Date == tarih.Date)
                .ToList();

            // 2. Hesapla
            decimal ciro = oGununSatislari.Sum(x => x.ToplamTutar );
            int islemSayisi = oGununSatislari.Count;

            // 3. Ekrana Bas
            lblSecilenTarih.Text = tarih.ToLongDateString();
            lblGecmisCiro.Text = ciro.ToString("C2");
            lblIslemAdedi.Text = $"{islemSayisi} Satış İşlemi";

            // Renklendirme (Ciro varsa Yeşil, yoksa Kırmızı)
            lblGecmisCiro.ForeColor = ciro > 0 ? Color.Green : Color.Gray;
        }
    }
}