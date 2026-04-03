using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EczaneOtomasyonu.Business.Abstract
{
    // Servis katmanımızın genel kuralları
    public interface IGenericService<T>
    {
        void TAdd(T t);       // Ekle
        void TDelete(T t);    // Sil
        void TUpdate(T t);    // Güncelle
        List<T> TGetList();   // Listele
        T TGetById(int id);   // ID'ye göre getir
    }
}