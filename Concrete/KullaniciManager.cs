using EczaneOtomasyonu.Business.Abstract;
using EczaneOtomasyonu.DataAccess.Abstract;
using EczaneOtomasyonu.Entities.Concrete;
using System.Linq;

namespace EczaneOtomasyonu.Business.Concrete
{
    public class KullaniciManager : GenericManager<Kullanicilar>, IGenericService<Kullanicilar>
    {
        public KullaniciManager(IGenericDal<Kullanicilar> dal) : base(dal)
        {
        }

        // --- GİRİŞ KONTROLÜ (LOGIN) ---
        public Kullanicilar GirisYap(string kadi, string sifre)
        {
            // Veritabanında bu isim ve şifreye sahip, durumu aktif olan kullanıcıyı ara
            var kullanici = TGetList()
                .FirstOrDefault(x => x.KullaniciAdi == kadi && x.SifreHash == sifre && x.Durum == true);

            return kullanici; // Bulursa kullanıcıyı, bulamazsa NULL döner
        }
    }
} 