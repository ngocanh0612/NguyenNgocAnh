using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ProductCategoryMVC.Controllers
{
    public class CategoeyController : Controller
    {
        // GET: CategoeyController
        public ActionResult Index()
        {
            return View();
        }

        // GET: CategoeyController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: CategoeyController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: CategoeyController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: CategoeyController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: CategoeyController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: CategoeyController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: CategoeyController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
