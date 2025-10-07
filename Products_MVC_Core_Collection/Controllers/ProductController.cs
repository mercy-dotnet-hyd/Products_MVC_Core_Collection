using Microsoft.AspNetCore.Mvc;
using Products_MVC_Core_Collection.Models;

namespace Products_MVC_Core_Collection.Controllers
{
    public class ProductController : Controller
    {
        public static List<Product> products = new List<Product>();
        public IActionResult Index()
        {
            return View(products);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Product product)
        {
            int nextId = products.Count + 1;
            product.Id = nextId;
            products.Add(product);
            return RedirectToAction("Index");
        }
        public IActionResult Edit(int id)
        {
            var existing=products.FirstOrDefault(x => x.Id == id);
            return View(existing);
        }
        [HttpPost]
        public IActionResult Edit(Product product) 
        {
            var existing=products.FirstOrDefault(y => y.Id == product.Id);
            if (existing != null)
            {
                existing.Name = product.Name;
                existing.Price= product.Price;
            }
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {
            var existing = products.FirstOrDefault(x => x.Id == id);
            
                return View(existing);
            
        }
        [HttpPost,ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var existing =products.FirstOrDefault(x => x.Id == id);

                products.Remove(existing);
                return RedirectToAction("Index");
        }
        public IActionResult Details(int id)
        {
            var existing = products.FirstOrDefault(y => y.Id == id);
            return View(existing);
        }
        }
    }

