using Microsoft.AspNetCore.Mvc;
using OnLineShop2026.Data;
using OnLineShop2026.Models;

namespace OnLineShop2026.Controllers
{
    public class ProductController : Controller
    {
    
        IProductRepository productRepository;

        public ProductController(IProductRepository prodRep)
        {
            this.productRepository = prodRep;
        }

        public IActionResult Index(Guid id)
        {
            var product = productRepository.TryGetById(id);
            if (product == null) return null;
            return View(product);
        }
    }
}
