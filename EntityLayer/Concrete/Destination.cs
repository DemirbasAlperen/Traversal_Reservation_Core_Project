using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityLayer.Concrete
{
    public class Destination       // Destination ; varış noktası, gidilecek yer
    {
        [Key]
        public int DestinationID { get; set; }
        public string City { get; set; }
        public string DayNight { get; set; }
        public double Price { get; set; }
        public string Image { get; set; }
        public string Description { get; set; }
        public int Capacity { get; set; }        // tur kapasitesi
        public bool Status { get; set; }         // tur aktif mi pasif mi
        public string CoverImage { get; set; }    // bu kısımdan sonrası tur detaylarının sütunlarını içerir.
        public string Details1 { get; set; }
        public string Details2 { get; set; }
        public string Image2 { get; set; }
        public List<Comment> Comments { get; set; }     // Comment ile Destination arasında ilişki kuruldu
    }
}
