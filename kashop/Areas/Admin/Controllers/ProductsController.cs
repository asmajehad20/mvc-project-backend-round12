using kashop.Data;
using kashop.Models;
using kashop.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace kashop.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductsController : Controller
    {
        ApplicationDbContext context = new ApplicationDbContext();
        public IActionResult Index()
        {
            //var products = context.Products.Join(context.Categories, p=>p.CategoryId, 
            //    c=>c.Id, (p,c)=> new
            //    {
            //        p.Name, p.Id, p.Description, p.Price, p.Image, CategoryName = c.Name
            //    }
            //);
            var products = context.Products.Include(p => p.Category).ToList();

            var productsVm = new List<ProductsViewModel>();

            foreach (var item in products)
            {
                var vm = new ProductsViewModel
                {
                    Id = item.Id,
                    Name = item.Name,
                    Description = item.Description,
                    Price = item.Price,
                    ImageUrl = $"{Request.Scheme}://{Request.Host}/imges/{item.Image}",
                    CategoryName = item.Category.Name
                };
                productsVm.Add(vm);
            }

            return View(productsVm);
        }

        public IActionResult Create()
        {
            ViewBag.Categories = context.Categories.ToList();
            return View(new Product());
        }

        public IActionResult Store(Product request, IFormFile file)
        {
            ViewBag.Categories = context.Categories.ToList();
            ModelState.Remove("File");
            if (!ModelState.IsValid) 
            {
                return View("Create", request);
            }

            if (file == null || file.Length == 0) 
            {
                ModelState.AddModelError("Image", "please upload an image");
                return View("Create", request);
            }

            var allowedExtentions = new[] { "jpg", "webp", "png" };
            var extension = Path.GetExtension(file.FileName).ToLower();
            if (allowedExtentions.Contains(extension))
            {
                ModelState.AddModelError("Image", "only jpg, webp and png files are allowed");
                return View("Create", request);
            }

            if (file.Length > 3 * 1024 * 1024) 
            {
                ModelState.AddModelError("Image", "Image size must be less than 3M");
                return View("Create", request);
            }

            //if (file != null && file.Length > 0) 
            //{
                var fileName = Guid.NewGuid().ToString();
                fileName += Path.GetExtension(file.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\imges", fileName);

                using (var stream = System.IO.File.Create(filePath))
                {
                    file.CopyTo(stream);
                }
                request.Image = fileName;

                context.Products.Add(request);
                context.SaveChanges();
                return RedirectToAction(nameof(Index));
            //}
            
            //return View("Create", request);
        }

        public IActionResult Edit(int id)
        {
            ViewBag.Categories = context.Categories.ToList();
            var product = context.Products.Find(id);
            return View(product);
        }

        public IActionResult Update(Product request, IFormFile? file)
        {
            var product = context.Products.Find(request.Id);

            product.Name = request.Name;
            product.Description = request.Description;
            product.Price = request.Price;
            product.Quantity = request.Quantity;
            product.CategoryId = request.CategoryId;

            if (file != null && file.Length > 0)
            {
                var oldfilePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\imges", product.Image);
                System.IO.File.Delete(oldfilePath);

                var fileName = Guid.NewGuid().ToString();
                fileName += Path.GetExtension(file.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\imges", fileName);

                using (var stream = System.IO.File.Create(filePath))
                {
                    file.CopyTo(stream);
                }
                product.Image = fileName;
            }
            context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Remove(int id)
        {
            var product = context.Products.Find(id);
            context.Products.Remove(product);
            context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }


    }
}
