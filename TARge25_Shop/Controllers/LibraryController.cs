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
        private readonly ILoanServices _loanServices;

        public LibraryController
            (
                IBookServices bookServices,
                IReaderServices readerServices,
                ILoanServices loanServices
            )
        {
            _bookServices = bookServices;
            _readerServices = readerServices;
            _loanServices = loanServices;
        }
        public async Task <IActionResult> Index()
        {
            var dto = new BookDto();
            var books = await _bookServices.GetBooksAsync(dto);
            var vm = books.Select(book => new LibraryIndexViewModel
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                PublishedYear = book.PublishedYear,
                IsAvailable = (bool)book.IsAvailable
            });
            return View(vm);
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
            var books = await _bookServices.GetBooksAsync(dto);

            var vm = books.Select(book => new LibraryIndexViewModel
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                PublishedYear = book.PublishedYear,
                IsAvailable = (bool)book.IsAvailable,
            });

            return View("Index", vm);
        }

        [HttpGet]
        public async Task<IActionResult> UpdateBook(Guid id)
        {
            var book = await _bookServices.DetailAsync(id);

            if (book == null)
            {
                return NotFound();
            }

            var vm = new BookUpdateViewModel();

            vm.Id = book.Id;
            vm.Title = book.Title;
            vm.Author = book.Author;
            vm.PublishedYear = book.PublishedYear;
            vm.IsAvailable = book.IsAvailable;

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateBook(BookUpdateViewModel vm)
        {
            var dto = new BookDto
            {
                Id = vm.Id,
                Title = vm.Title,
                Author = vm.Author,
                PublishedYear = vm.PublishedYear,
                IsAvailable = vm.IsAvailable
            };

            var result = await _bookServices.Update(dto);

            if (result == null)
            {
                return View();
            }

            return View("Index");

        }

        [HttpGet]
        public async Task<IActionResult> DeleteBook(Guid Id)
        {
            var book = await _bookServices.DetailAsync(Id);

            if (book == null)
            {
                return NotFound();
            }

            var vm = new BookDeleteViewModel();

            vm.Id = book.Id;
            vm.Title = book.Title;
            vm.Author = book.Author;
            vm.PublishedYear = book.PublishedYear;
            vm.IsAvailable = book.IsAvailable;

            if (!book.IsAvailable)
            {
                TempData["ErrorMessage"] = "Book has active loans!!";
                return RedirectToAction("Index");
            }

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteBookConfirmation(Guid Id)
        {
            var book = await _bookServices.Delete(Id);

            if (book == null)
            {
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index));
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

        [HttpGet]
        public IActionResult CreateLoan()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> SearchReaders(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return Json(new List<object>());

            var readers = await _readerServices.SearchAsync(query);

            var result = readers.Select(reader => new
            {
                id = reader.Id,
                label = reader.FullName,
                label2 = reader.Email
            });

            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> SearchBooks(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return Json(new List<object>());

            var books = await _bookServices.SearchAsync(query);

            var result = books.Select(book => new
            {
                id = book.Id,
                label = book.Title,
                label2 = book.PublishedYear,
                label3 = book.Author
            });

            return Json(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateLoan(LoanCreateViewModel vm)
        {
            var dto = new LoanDto
            {
                Id = Guid.NewGuid(),
                BookId = vm.BookId,
                ReaderId = vm.ReaderId,
                LoanDate = DateTime.Now,
            };

            var result = await _loanServices.Create(dto);

            if (result == null)
            {
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction("Loans");
        }

        [HttpGet]
        public async Task<IActionResult> Loans(string title, Guid? id, bool? isReturned)
        {
            var loans = await _loanServices.GetLoansAsync(title, id, isReturned);

            var result = loans.Select(loan => new LoansViewModel
                {
                    Id = loan.Id,
                    BookId = loan.BookId,
                    ReaderId = loan.ReaderId,
                    LoanDate = loan.LoanDate,
                    ReturnDate = loan.ReturnDate,

                    Title = loan.BookTitle,
                    Reader = loan.ReaderName
                }).ToList();

            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> ReturnLoan(Guid id)
        {
            var loan = await _loanServices.DetailAsync(id);

            if (loan == null)
            {
                return NotFound();
            }

            var vm = new LoanUpdateViewModel();

            vm.Id = loan.Id;
            vm.BookId = loan.BookId;
            vm.ReaderId = loan.ReaderId;
            vm.LoanDate = loan.LoanDate;
            vm.ReturnDate = DateTime.Now;

            vm.Title = loan.Book.Title;
            vm.Reader = loan.Reader.FullName;

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> ReturnLoan(LoanUpdateViewModel vm)
        {
            var dto = new LoanDto
            {
                Id = vm.Id,
                BookId = vm.BookId,
                ReaderId = vm.ReaderId,
                LoanDate = vm.LoanDate,
                ReturnDate = DateTime.Now
            };

            var result = await _loanServices.ReturnLoanAsync(dto);
            

            if (result == null)
            {
                return View(vm);
            }

            return RedirectToAction("Loans");
        }
    }
}
