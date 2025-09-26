using BusinessLayer.Abstract;
using DataAccessLayer.Abstract;
using EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Concrete
{
    public class AboutManager : IAboutService
    {
        IAboutDal _aboutDal;                       // Dependency Injection yapısı buradaki gibidir. AboutDal a ulaşmam için bu gereklidir çünkü değerlerim orada

        public AboutManager(IAboutDal aboutDal)
        {
            _aboutDal = aboutDal;
        }

        public void TAdd(About t)
        {
            _aboutDal.Insert(t);           // Yukarıdaki DI yapısını yazarak, IGenericDal da bulunan CRUD metotlarını kullanabilirim artık.
        }

        public void TDelete(About t)
        {
            _aboutDal.Delete(t);
        }

        public About TGetByID(int id)
        {
            throw new NotImplementedException();
        }

        public List<About> TGetList()
        {
            return _aboutDal.GetList();        // Listeleme için yazdığım metot türü void olmadığı için return yazmak zorundayım yoksa hata döndürür.   
        }

        public void TUpdate(About t)
        {
            _aboutDal.Update(t);
        }
    }
}
