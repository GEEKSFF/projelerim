using System;
using EczaneOtomasyonu.Business.Abstract;
using EczaneOtomasyonu.DataAccess.Abstract;
using EczaneOtomasyonu.Entities.Concrete;
using EczaneOtomasyonu.DataAccess.Repositories; // GenericRepository için
using System.Linq;

namespace EczaneOtomasyonu.Business.Concrete
{
    public class SatisManager : GenericManager<Satislar>, IGenericService<Satislar>
    {
        // Stok işlemleri için StokManager'a veya Dal'a ihtiyacımız var
        GenericRepository<StokPartileri> _stokDal;

        public SatisManager(IGenericDal<Satislar> dal) : base(dal)
        {
            _stokDal = new GenericRepository<StokPartileri>();
        }

        // Satış Sonrası Stoktan Düşme Metodu
        public void StoktanDus(int? ilacId, int satilanAdet)
        {
            // 1. Bu ilaca ait stokları bul (Tarihi en yakın olandan başla - FEFO Kuralı)
            var stoklar = _stokDal.GetList()
                            .Where(x => x.IlacId == ilacId && x.KalanAdet > 0)
                            .OrderBy(x => x.SonKullanmaTarihi)
                            .ToList();

            int dusulecekMiktar = satilanAdet;

            foreach (var stok in stoklar)
            {
                if (dusulecekMiktar <= 0) break;

                if (stok.KalanAdet >= dusulecekMiktar)
                {
                    // Bu partide yeterince stok var, hepsini buradan düş
                    stok.KalanAdet -= dusulecekMiktar;
                    dusulecekMiktar = 0;
                }
                else
                {
                    // Bu partidekini bitir, kalanı diğer partiden düşeceğiz
                    dusulecekMiktar -= stok.KalanAdet;
                    stok.KalanAdet = 0;
                }

                // Güncellenen stoğu kaydet
                _stokDal.Update(stok);
            }
        }
        // --- PUAN KAZANDIRMA SİSTEMİ ---
        public void PuanEkle(int hastaId, decimal toplamTutar)
        {
            if (hastaId <= 0) return; // Hasta seçilmediyse (Misafir) puan yok.

            // 1. Puan Hesabı: Her 100 TL için 1 Puan (Örnek: %1)
            int kazanilanPuan = (int)(toplamTutar * 0.01m);

            if (kazanilanPuan == 0) return;

            // 2. Hasta Yöneticisi ve Puan Yöneticisi
            var hastaManager = new HastaManager(new DataAccess.Repositories.GenericRepository<Hastalar>());
            var puanManager = new GenericManager<PuanHareketleri>(new DataAccess.Repositories.GenericRepository<PuanHareketleri>());

            // 3. Hastanın Bakiyesini Artır
            var hasta = hastaManager.TGetById(hastaId);
            if (hasta != null)
            {
                hasta.PuanBakiyesi = (hasta.PuanBakiyesi ?? 0) + kazanilanPuan;
                hastaManager.TUpdate(hasta);
            }

            // 4. Puan Hareketini Kaydet (Log)
            PuanHareketleri hareket = new PuanHareketleri();
            hareket.HastaId = hastaId;
            hareket.IslemTuru = "Kazanılan";
            hareket.PuanMiktari = kazanilanPuan;
            hareket.Tarih = DateTime.Now.ToUniversalTime();
            hareket.Aciklama = $"Satıştan kazanılan puan (Tutar: {toplamTutar:C2})";

            puanManager.TAdd(hareket);
        }
    }
}