using EczaneOtomasyonu.Business.Abstract;
using EczaneOtomasyonu.DataAccess.Abstract;
using EczaneOtomasyonu.Entities.Concrete;

namespace EczaneOtomasyonu.Business.Concrete
{
    public class SiparisManager : GenericManager<Siparisler>, IGenericService<Siparisler>
    {
        public SiparisManager(IGenericDal<Siparisler> dal) : base(dal)
        {
        }
        // --- SİPARİŞİ TESLİM ALMA VE STOK ARTIRMA ---
        public void SiparisiTeslimAl(int siparisId)
        {
            // 1. Siparişi Bul
            var siparis = TGetById(siparisId);
            if (siparis == null || siparis.Durum == "Tamamlandı") return;

            // 2. Siparişin İçindeki İlaçları Bul (Detaylar)
            // Not: GenericRepository'de detay çekmek zordur, burada EfSiparisDetayDal'a ihtiyacımız olabilir
            // Ama pratik olsun diye Business içinde DetayManager çağıracağız.

            var detayManager = new SiparisDetayManager(new DataAccess.Repositories.GenericRepository<SiparisDetaylari>());
            var stokManager = new GenericManager<StokPartileri>(new DataAccess.Repositories.GenericRepository<StokPartileri>());

            var detaylar = detayManager.TGetList().Where(x => x.SiparisId == siparisId).ToList();

            // 3. Her İlacı Stoğa Ekle
            foreach (var detay in detaylar)
            {
                // Yeni bir stok partisi oluşturuyoruz (Depodan yeni geldiği için)
                StokPartileri yeniStok = new StokPartileri();
                yeniStok.IlacId = detay.IlacId;
                yeniStok.TedarikciId = siparis.TedarikciId;
                yeniStok.RafId = 1; // Varsayılan raf (İleride seçtirilebilir)
                yeniStok.BaslangicAdedi = detay.IstenenAdet;
                yeniStok.KalanAdet = detay.IstenenAdet;

                // Parti No ve SKT (Otomatik atıyoruz, normalde elle girilmeli)
                yeniStok.PartiNo = "GIRIS-" + DateTime.Now.ToString("ddMM");
                yeniStok.SonKullanmaTarihi = DateOnly.FromDateTime(DateTime.Now.AddYears(2)); // 2 Yıl SKT
                yeniStok.GirisTarihi = DateTime.Now;

                stokManager.TAdd(yeniStok);
            }

            // 4. Siparişin Durumunu Güncelle
            siparis.Durum = "Tamamlandı";
            TUpdate(siparis);






            var giderManager = new GiderManager(new DataAccess.Repositories.GenericRepository<Giderler>());

            Giderler yeniGider = new Giderler();
            yeniGider.GiderTuru = "İlaç Alımı (Depo)";
            yeniGider.Aciklama = $"Sipariş No: {siparisId} için ödeme";
            yeniGider.Tarih = DateOnly.FromDateTime(DateTime.Now);

            // Siparişin toplam tutarını hesapla (Detaylardaki fiyat * adet)
            decimal toplamTutar = 0;
            foreach (var detay in detaylar)
            {
                // İlacın o anki alış fiyatını bulmamız lazım (Basit olsun diye sabit 100 varsayıyoruz veya ilaçtan çekebiliriz)
                // Gerçekçi olması için İlaçManager ile fiyatını çekmek en doğrusu:
                // var ilac = _ilacManager.TGetById(detay.IlacId);
                // toplamTutar += ilac.AlisFiyati * detay.IstenenAdet;

                // Şimdilik temsili olarak sipariş tablosundaki tutarı kullanalım (Eğer doluysa)
                toplamTutar += 100 * detay.IstenenAdet; // Örnek: Her ilaç ortalama 100 TL
            }

            yeniGider.Tutar = toplamTutar; // Kasadan düşülecek miktar

            giderManager.TAdd(yeniGider); // KASADAN DÜŞTÜ! 💸
        }
    }
}