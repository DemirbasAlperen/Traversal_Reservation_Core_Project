using BusinessLayer.Concrete;
using DataAccessLayer.EntityFramework;
using EntityLayer.Concrete;
using Microsoft.AspNetCore.Mvc;

namespace TraversalCoreProject.Controllers
{
    public class DestinationController : Controller
    {
        DestinationManager _destinationManager = new DestinationManager(new EfDestinationDal());    // nesne örneği 
        public IActionResult Index()
        {
            var values = _destinationManager.TGetList();    // Listeleme işlemi
            return View(values);
        }

        [HttpGet]
        public IActionResult DestinationDetails(int id)     // buradaki id yi Comment ile ilişkilendirmem gerekiyor bunuda DestinationDetails de yaptık
        {
            ViewBag.i = id;   // id yi taşımak için kullandım
            var values = _destinationManager.TGetByID(id);
            return View(values);
        }
        [HttpPost]
        public IActionResult DestinationDetails(Destination p)
        {
            return View();
        }
    }
}
