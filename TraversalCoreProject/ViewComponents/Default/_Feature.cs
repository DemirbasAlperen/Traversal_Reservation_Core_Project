using BusinessLayer.Concrete;
using DataAccessLayer.EntityFramework;
using Microsoft.AspNetCore.Mvc;

namespace TraversalCoreProject.ViewComponents.Default
{
    public class _Feature : ViewComponent
    {
        FeatureManager featureManager = new FeatureManager(new EfFeatureDal());    // FeatureManager nesne örneği türettik.
        public IViewComponentResult Invoke()
        {
            // var values = featureManager.TGetList();
            // Bu alan yarım kaldı. Burada soru soruldu; ViewBag kullanmadan burada verileri nasıl çekebiliriz.
            return View();
        }
    }
}
