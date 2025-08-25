using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Mvc_Demo_Controllers;


namespace Mvc_Demo_Controllers
{


    public class ProductsController : Controller
    {
        private readonly ProductRepo _productRepo;

        public ProductsController(IDbConnection dbConnection)
        {
            _productRepo = new ProductRepo(dbConnection);
        }

        public IActionResult Index()
        {
            var products = _productRepo.GetAllProducts();
            return View(products);
        }
        [HttpPost]
        public IActionResult Create()
        {
            return View();
        }
        public IActionResult Create(string name, decimal price)
        {
            if (price >= 0 && ModelState.IsValid)
            {
                var productId = _productRepo.AddProduct(name, price);
                return RedirectToAction("Index");
            }
            else return View();

        }
      
    }
}