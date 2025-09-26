using BusinessLayer.Concrete;
using DataAccessLayer.EntityFramework;
using EntityLayer.Concrete;
using Microsoft.AspNetCore.Mvc;

namespace TraversalCoreProject.Controllers
{
    public class CommentController : Controller      // Yorum yapma kısmı için ve Ajax için kullandık
    {
        CommentManager commentManager = new CommentManager(new EfCommentDal());   // CommentManager sayfaya çağrıldı

        [HttpGet]
        public PartialViewResult AddComment(int id)          // partial kullanacağımız için burada partial türünde tanımladık.
        {
            ViewBag.destId = id;
            return PartialView();
        }

        [HttpPost]
        public IActionResult AddComment(Comment p)    // Comment den bir p parametresi türettik.
        {
            p.CommentDate = Convert.ToDateTime(DateTime.Now.ToShortDateString());    // parametre olarak tarihi çektik
            p.CommentState = true;     // parametre olarak durumu çektik
            commentManager.TAdd(p);
            return RedirectToAction("Index", "Destination");
        }
    }
}
