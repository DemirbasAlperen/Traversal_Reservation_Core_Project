using DataAccessLayer.Abstract;
using DataAccessLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repository
{
    public class GenericRepository<T> : IGenericDal<T> where T : class              // Dışarıdan T entity değeri alacak 
    {
        public void Delete(T t)
        {
            using var c = new Context();     // using ile Context otomatik olarak kapatılır.
            c.Remove(t);       // nesne silinmek üzere işaretlenir.
            c.SaveChanges();   // veritabanında silinme işlemi yapılır ve kayıt edilir
        }

        public T GetByID(int id)
        {
            using var c = new Context();
            return c.Set<T>().Find(id);
        }

        public List<T> GetList()
        {
            using var c = new Context();
            return c.Set<T>().ToList();        // Set<T>(), Entity Framework’te DbSet<T>’e erişir.
        }

        public List<T> GetListByFilter(Expression<Func<T, bool>> filter)     // şarta göre listeleme
        {
            using var c = new Context();
            return c.Set<T>().Where(filter).ToList();      // Verileri şarta göre filtreleyip listeledik.
        }

        public void Insert(T t)
        {
            using var c = new Context();      // veritabanı nesne örneği
            c.Add(t);       // t den gelen değeri ekle    
            c.SaveChanges();   // Kayıt edilecek
        }

        public void Update(T t)
        {
            using var c = new Context();
            c.Update(t);    // t den gelen değeri güncelle
        }
    }
}
