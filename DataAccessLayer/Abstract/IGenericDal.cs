using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Abstract
{
    public interface IGenericDal<T>      // Generic yapıları oluşturacağımız interface yapısı burada  // Burada ki T parametresi bizim entity mize karşılık gelecek.
    {
        void Insert(T t);        // T : Çalıştığım entity || t(bu farklı isimle de tanımlanabilir p gibi) : dışarıdan alınan parametre
        void Update(T t);
        void Delete(T t);
        List<T> GetList();
        T GetByID(int id);  // Destination da id ye göre getirme işlemi için buraya dahil ettik.
        List<T> GetListByFilter(Expression<Func<T, bool>> filter);    // şarta göre listeleme metodu (yorumlar için)  // buradaki filter isim
    }
}
