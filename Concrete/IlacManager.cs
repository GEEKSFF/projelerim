using EczaneOtomasyonu.Business.Abstract;
using EczaneOtomasyonu.DataAccess.Abstract;
using EczaneOtomasyonu.Entities.Concrete; // İlaçlar varlığının olduğu yer
using System.Collections.Generic;
using System.Linq;

namespace EczaneOtomasyonu.Business.Concrete
{
    // IlacManager, GenericManager'ın tüm özelliklerini miras alır.
    // Böylece "Ekle, Sil, Listele" kodlarını tekrar yazmayız.
    public class IlacManager : GenericManager<Ilaclar>, IGenericService<Ilaclar>
    {
        // Yapıcı Metot (Constructor)
        public IlacManager(IGenericDal<Ilaclar> dal) : base(dal)
        {
        }

        // --- BARKODA GÖRE İLAÇ BULMA ---
        public Ilaclar BarkodaGoreGetir(string barkod)
        {
            // Veritabanındaki tüm ilaçlar arasında barkodu eşleşen İLK ilacı getirir.
            // Eğer yoksa null (boş) döner.
            return TGetList().FirstOrDefault(x => x.Barkod == barkod);
        }


    }
}