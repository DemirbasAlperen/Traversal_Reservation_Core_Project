using EntityLayer.Concrete;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Concrete
{
    public class Context : IdentityDbContext<AppUser, AppRole, int>      // Context sınıfı DbContext den miras aldı // Identity kullandığımız için artık IdentitydbContext den miras alacak. Ayrıca AppUser ve AppRole overload ını tanımladık yanına da türü olan int türünü tanımladık  
    {
        // Parametresiz constructor (eski kod uyumluluğu için)
        public Context()
        {

        }

        // DbContextOptions constructor (AddDbContext için gerekli)
        public Context(DbContextOptions<Context> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)  // Bu metod bu şekilde tanımlanır farklı isimle tanımlanamaz 
        {
            // Sadece options configure edilmemişse connection string kullan
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=ALPEREN\\MSSQL2022;Database=TraversalDB;User Id=sa;Password=54321;TrustServerCertificate=True");
            }
        }

        public DbSet<About> Abouts { get; set; }        // entityleri Sql e yansıtmak için köprü görevi görecek olan propertyler
        public DbSet<About2> About2s { get; set; }        // Burada bütün entitylerim için DbSet çağırmam gerekiyor ve tablo isimleri de s takısı almış halleri olacak.
        public DbSet<Contact> Contacts { get; set; }        
        public DbSet<Destination> Destinations { get; set; }        
        public DbSet<Feature> Features { get; set; }        
        public DbSet<Feature2> Feature2s { get; set; }        
        public DbSet<Guide> Guides { get; set; }        
        public DbSet<Newsletter> Newsletters { get; set; }        
        public DbSet<SubAbout> SubAbouts { get; set; }        
        public DbSet<Testimonial> Testimonials { get; set; }  
        public DbSet<Comment> Comments { get; set; }  

        // AppUser ve AppRole burada çağrılmasına gerek yoktur. Kendisi otomatik çağıracaktır.
        
    }
}
