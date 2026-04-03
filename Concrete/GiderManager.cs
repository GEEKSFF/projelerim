using EczaneOtomasyonu.Business.Abstract;
using EczaneOtomasyonu.DataAccess.Abstract;
using EczaneOtomasyonu.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EczaneOtomasyonu.Business.Concrete
{
    public class GiderManager : GenericManager<Giderler>, IGenericService<Giderler>
    {
        public GiderManager(IGenericDal<Giderler> dal) : base(dal)
        {
        }

        // Bugünün toplam giderini hesaplayan özel metot
        public decimal GunlukGiderHesapla()
        {
            var bugun = DateOnly.FromDateTime(DateTime.Now);

            
            return TGetList()
                .Where(x => x.Tarih.HasValue && x.Tarih.Value == bugun)
                .Sum(x => x.Tutar);
        }
    }
}