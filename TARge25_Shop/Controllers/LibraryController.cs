using Microsoft.AspNetCore.Mvc;
using TARge25_Shop.Core.ServiceInterface.ILibrary;
using TARge25_Shop.Data;

namespace TARge25_Shop.Controllers
{
    public class LibraryController : Controller
    {
        private readonly IBookServices _bookServices;
        private readonly TARge25_ShopContext _context;

        public LibraryController
            (
                IBookServices bookServices,
                TARge25_ShopContext context
            )
        {
            _bookServices = bookServices;
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
