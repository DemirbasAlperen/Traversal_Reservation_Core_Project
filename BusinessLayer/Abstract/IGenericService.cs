using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Abstract
{
    public interface IGenericService<T>
    {
        void TAdd(T t);    // ekle
        void TDelete(T t);  // Sil
        void TUpdate(T t);   // Güncelle
        List<T> TGetList();    // Listele
        T TGetByID(int id);   // Id ye göre getir
    }
}
