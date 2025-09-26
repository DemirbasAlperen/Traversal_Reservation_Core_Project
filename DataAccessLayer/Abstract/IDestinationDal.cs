using EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Abstract
{
    public interface IDestinationDal : IGenericDal<Destination>       // IGenericDal dan miras alarak CRUD işlemlerini generic yapıda kullanmış olduk. Buradaki Destination T ye karşılık gelen entity dir.
    {
    }
}
