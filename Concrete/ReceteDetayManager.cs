using EczaneOtomasyonu.Business.Abstract;
using EczaneOtomasyonu.DataAccess.Abstract;
using EczaneOtomasyonu.Entities.Concrete;

namespace EczaneOtomasyonu.Business.Concrete
{
    public class ReceteDetayManager : GenericManager<ReceteDetaylari>, IGenericService<ReceteDetaylari>
    {
        public ReceteDetayManager(IGenericDal<ReceteDetaylari> dal) : base(dal)
        {
        }
    }
}