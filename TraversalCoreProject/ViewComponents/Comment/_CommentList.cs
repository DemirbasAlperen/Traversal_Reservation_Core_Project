using BusinessLayer.Concrete;
using DataAccessLayer.EntityFramework;
using Microsoft.AspNetCore.Mvc;

namespace TraversalCoreProject.ViewComponents.Comment
{
    public class _CommentList:ViewComponent
    {
        CommentManager commentManager = new CommentManager(new EfCommentDal());  // CommentManager buraya çağrıldı
        public IViewComponentResult Invoke(int id)   // buradaki işlemi id kullanarak gerçekleştirmem gerek o yüzden id tanımladım
        {
            var values = commentManager.TGetDestinationById(id);
            return View(values);
        }
    }
}
