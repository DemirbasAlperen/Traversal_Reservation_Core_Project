using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityLayer.Concrete
{
    public class AppUser : IdentityUser<int>    // IdentityUser den miras aldık
    {
        // Miras aldığımız IdentityUser içinde Username, name, phonenumber gibi veriler dolu olarak gelecek biz burada ekstra içinde olmasını istediklerimizi ekleyeceğiz.
        public string ImageUrl { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Gender { get; set; }
    }
}
