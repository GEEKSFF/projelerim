using EczaneOtomasyonu.Business.Abstract;
using EczaneOtomasyonu.DataAccess.Abstract;
using EczaneOtomasyonu.Entities.Concrete;

namespace EczaneOtomasyonu.Business.Concrete
{
    public class DoktorManager : GenericManager<Doktorlar>, IGenericService<Doktorlar>
    {
        public DoktorManager(IGenericDal<Doktorlar> dal) : base(dal)
        {
        }
    }
}