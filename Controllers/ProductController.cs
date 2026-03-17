using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ProductCategoryMVC.Controllers
{
    public class ProductController : Controller
    {
        // GET: ProductController
        public ActionResult Index()
        {
            var data = from p in Data.SeedData.Product
                       join c in Data.SeedData.Category on p.CategoryId equals c.CategoryId
                       select new Models.ProductViewModel
                       {
                           ProductId = p.ProductId,
                           ProductName = p.ProductName,
                           ProductPrice = p.ProductPrice,
                           CategoryName = c.CategoryName
                       };
            return View(data);
        }
        // GET: ProductController/Details/5
        public ActionResult Details(int id)
        {
            var product = Data.SeedData.Product.FirstOrDefault(p => p.ProductId == id);
            var category = Data.SeedData.Category.FirstOrDefault(c => c.CategoryId == product.CategoryId);
            var productViewModel = new Models.ProductViewModel
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                ProductPrice = product.ProductPrice,
                CategoryName = category.CategoryName
            };
            return View(productViewModel);
        }

        // GET: ProductController/Create
        public ActionResult Create()
        {
            ViewBag.CategoryId = new SelectList(Data.SeedData.Category, "CategoryId", "CategoryName");
            return View();
        }

        // POST: ProductController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Models.Product newProduct)
        {
            if (ModelState.IsValid)
            {
                newProduct.ProductId = Data.SeedData.Product.Max(p => p.ProductId) + 1;//Tu dong tang 1
                Data.SeedData.Product.Add(newProduct);//Them san pham moi vao danh sach san pham

                return RedirectToAction(nameof(Index));//Chuyen huong ve trang danh sach san pham sau khi them moi thanh cong
            }
            //Neu du lieu khong hop le, hien thi lai form tao san pham va truyen lai danh sach danh muc de nguoi dung chon lai
            //ViewBag.CategoryId = new SelectList(Data.SeedData.Category, "CategoryId", "CategoryName", newProduct.CategoryId);

            return View(newProduct);//Truyen lai doi tuong san pham moi de hien thi lai form va bao loi neu co loi xay ra trong qua trinh tao san pham moi

        }

        // GET: ProductController/Edit/5
        public ActionResult Edit(int id)
        {
            var product = Data.SeedData.Product.FirstOrDefault(p => p.ProductId == id);
            if (product == null)
            {
                return NotFound();
            }
            ViewBag.CategoryId = new SelectList(Data.SeedData.Category, "CategoryId", "CategoryName", product.CategoryId);
            return View(product);
        }

        // POST: ProductController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Models.Product editProduct)
        {
            var existingProduct = ProductCategoryMVC.Data.SeedData.Product.FirstOrDefault(p => p.ProductId == editProduct.ProductId);
            if (existingProduct == null)
            {
                return NotFound();
            }
            existingProduct.ProductName = editProduct.ProductName;
            existingProduct.ProductPrice = editProduct.ProductPrice;
            existingProduct.CategoryId = editProduct.CategoryId;
            return RedirectToAction(nameof(Index));
        }


        // GET: ProductController/Delete/5
        public ActionResult Delete(int id)
        {
            var product = Data.SeedData.Product.FirstOrDefault(p => p.ProductId == id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        // POST: ProductController/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var product = Data.SeedData.Product.FirstOrDefault(p => p.ProductId == id);//Tim san pham can xoa theo id
            if (product == null)//Neu ko tim thay san pham, hien thi 404
            {
                return NotFound();
            }
            Data.SeedData.Product.Remove(product);//Xoa san pham khoi danh sach san pham
            return RedirectToAction(nameof(Index));
        }
    }
}