using EczaneOtomasyonu.Business.Abstract;
using EczaneOtomasyonu.DataAccess.Abstract;
using EczaneOtomasyonu.Entities.Concrete;

namespace EczaneOtomasyonu.Business.Concrete
{
    public class SiparisDetayManager : GenericManager<SiparisDetaylari>, IGenericService<SiparisDetaylari>
    {
        public SiparisDetayManager(IGenericDal<SiparisDetaylari> dal) : base(dal)
        {
        }
    }
}