using EczaneOtomasyonu.Business.Abstract;
using EczaneOtomasyonu.DataAccess.Abstract;
using EczaneOtomasyonu.Entities.Concrete;
using System.Linq;

namespace EczaneOtomasyonu.Business.Concrete
{
    public class AyarManager : GenericManager<SistemAyarlari>, IGenericService<SistemAyarlari>
    {
        public AyarManager(IGenericDal<SistemAyarlari> dal) : base(dal)
        {
        }

        // Tek satır ayar olduğu için direkt onu getiren metot
        public SistemAyarlari Getir()
        {
            return TGetList().FirstOrDefault();
        }
    }
}