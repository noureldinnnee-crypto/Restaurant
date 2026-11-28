using AspNetCoreGeneratedDocument;
using Microsoft.AspNetCore.Mvc;
using Restaurant.BLL.Repository;

namespace Restaurant.PL.Controllers
{
    public class MenuController :Controller
    {
        private MenuRepository _menuRepository;
        public MenuController(MenuRepository menuRepository)
        {
            _menuRepository = menuRepository;
        }
        
        public IActionResult Index()
        {
            var products = _menuRepository.GetAll();
            return View(products);
        }
        public IActionResult Search(String search)
        {
            var products = _menuRepository.GetAll().AsQueryable();
            if ((!String.IsNullOrWhiteSpace(search)))
            {
                products = products.Where(p => p.Name.ToLower().Contains(search));
            }
            return View(products.ToList());
        }
        
    }
}
