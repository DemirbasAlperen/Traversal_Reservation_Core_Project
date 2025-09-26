using BusinessLayer.Concrete;
using DataAccessLayer.EntityFramework;
using Microsoft.AspNetCore.Mvc;

namespace TraversalCoreProject.ViewComponents.Default
{
    public class _PopularDestinations : ViewComponent
    {
        DestinationManager _destinationManager = new DestinationManager(new EfDestinationDal());      // DestinationManager den burada bir nesne örneği türettik. Parametreli nesne örneği
        public IViewComponentResult Invoke()
        {
            var values = _destinationManager.TGetList(); // Listeleme işlemi
            return View(values);
        }
    }
}
