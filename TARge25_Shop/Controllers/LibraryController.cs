using Microsoft.AspNetCore.Mvc;
using TARge25_Shop.Core.Dto.Library;
using TARge25_Shop.Core.ServiceInterface.ILibrary;
using TARge25_Shop.Data;
using TARge25_Shop.Models.Library;

namespace TARge25_Shop.Controllers
{
    public class LibraryController : Controller
    {
        private readonly IBookServices _bookServices;
        private readonly IReaderServices _readerServices;
        private readonly TARge25_ShopContext _context;

        public LibraryController
            (
                IBookServices bookServices,
                IReaderServices readerServices,
                TARge25_ShopContext context
            )
        {
            _bookServices = bookServices;
            _readerServices = readerServices;
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult CreateBook()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateBook(BookCreateViewModel vm)
        {
            var dto = new BookDto
            {
                Title = vm.Title,
                Author = vm.Author,
                PublishedYear = vm.PublishedYear
            };

            var result = await _bookServices.Create(dto);

            if (result == null)
            {
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> GetBooksBy(BookDto dto)
        {
            var result = await _bookServices.GetBooksBy(dto);

            var vm = result.Select(book => new LibraryIndexViewModel
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                PublishedYear = book.PublishedYear,
                IsAvailable = true
            });

            return View("Index", vm);
        }

        [HttpGet]
        public IActionResult CreateReader()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateReader(ReaderCreateViewModel vm)
        {
            var dto = new ReaderDto
            {
                FullName = vm.FullName,
                Email = vm.Email
            };

            var result = await _readerServices.Create(dto);

            if (result == null)
            {
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
