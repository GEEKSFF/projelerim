using EczaneOtomasyonu.Business.Abstract;
using EczaneOtomasyonu.DataAccess.Abstract;
using EczaneOtomasyonu.Entities.Concrete;

namespace EczaneOtomasyonu.Business.Concrete
{
    public class ReceteManager : GenericManager<Receteler>, IGenericService<Receteler>
    {
        public ReceteManager(IGenericDal<Receteler> dal) : base(dal)
        {
        }
    }
}