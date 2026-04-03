using EczaneOtomasyonu.Business.Abstract;
using EczaneOtomasyonu.DataAccess.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EczaneOtomasyonu.Business.Concrete
{
    // Burası DataAccess ile konuşan ana merkezdir.
    public class GenericManager<T> : IGenericService<T> where T : class
    {
        // DataAccess katmanındaki GenericDal'ı çağırıyoruz
        IGenericDal<T> _dal;

        public GenericManager(IGenericDal<T> dal)
        {
            _dal = dal;
        }

        public void TAdd(T t)
        {
            // İleride buraya "if" ile kurallar yazacağız
            _dal.Insert(t);
        }

        public void TDelete(T t)
        {
            _dal.Delete(t);
        }

        public T TGetById(int id)
        {
            return _dal.GetByID(id);
        }

        public List<T> TGetList()
        {
            return _dal.GetList();
        }

        public void TUpdate(T t)
        {
            _dal.Update(t);
        }
    }
}