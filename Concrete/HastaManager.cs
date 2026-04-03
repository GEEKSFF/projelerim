using EczaneOtomasyonu.Business.Abstract;
using EczaneOtomasyonu.DataAccess.Abstract;
using EczaneOtomasyonu.Entities.Concrete; // Hastalar tablosu burada
using System.Collections.Generic;
using System.Linq;

namespace EczaneOtomasyonu.Business.Concrete
{
    public class HastaManager : GenericManager<Hastalar>, IGenericService<Hastalar>
    {
        public HastaManager(IGenericDal<Hastalar> dal) : base(dal)
        {
        }

        // TC Kimlik No ile arama yapmak için özel metod
        public List<Hastalar> TCyeGoreAra(string tc)
        {
            return TGetList().Where(x => x.TcKimlikNo.Contains(tc)).ToList();
        }

        // İsimle arama
        public List<Hastalar> IsmeGoreAra(string ad)
        {
            return TGetList().Where(x => x.Ad.ToLower().Contains(ad.ToLower())).ToList();
        }
    }
}