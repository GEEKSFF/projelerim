using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EczaneOtomasyonu.Business.Abstract;
using EczaneOtomasyonu.DataAccess.Abstract;
using EczaneOtomasyonu.Entities.Concrete;

namespace EczaneOtomasyonu.Business.Concrete
{
    public class SatisDetayManager : GenericManager<SatisDetaylari>, IGenericService<SatisDetaylari>
    {
        public SatisDetayManager(IGenericDal<SatisDetaylari> dal) : base(dal)
        {
        }
    }
}
