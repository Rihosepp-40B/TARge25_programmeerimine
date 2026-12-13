using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TARge25_Shop.Core.Domain.Library;
using TARge25_Shop.Core.Dto.Library;
using TARge25_Shop.Core.ServiceInterface.ILibrary;
using TARge25_Shop.Data;
using TARge25_Shop.Models.Kindergarten;
using TARge25_Shop.Models.Library;

namespace TARge25_Shop.Controllers
{
    public class LibraryController : Controller
    {
        private readonly IBookServices _bookServices;
        private readonly IReaderServices _readerServices;
        private readonly ILoanServices _loanServices;
        private readonly TARge25_ShopContext _context;

        public LibraryController
            (
                IBookServices bookServices,
                IReaderServices readerServices,
                ILoanServices loanServices,
                TARge25_ShopContext context
            )
        {
            _bookServices = bookServices;
            _readerServices = readerServices;
            _loanServices = loanServices;
            _context = context;
        }
        public IActionResult Index()
        {
            var vm = _context.Books
                .Select(book => new LibraryIndexViewModel
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                PublishedYear = book.PublishedYear,
                IsAvailable = book.IsAvailable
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
            IQueryable<Book> query = _context.Books;

            if (!string.IsNullOrEmpty(dto.Title))
            {
                query = query.Where(book => book.Title.Contains(dto.Title));
            }

            if (!string.IsNullOrEmpty(dto.Author))
            {
                query = query.Where(book => book.Author.Contains(dto.Author));
            }

            if (dto.PublishedYear > 0)
            {
                query = query.Where(book => book.PublishedYear == dto.PublishedYear);
            }

            if (dto.IsAvailable.HasValue)
            {
                query = query.Where(book => book.IsAvailable == dto.IsAvailable.Value);
            }

            var result = await query.ToListAsync();

            var vm = result.Select(book => new LibraryIndexViewModel
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                PublishedYear = book.PublishedYear,
                IsAvailable = book.IsAvailable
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

            var readers = await _context.Readers
                .Where(reader => reader.FullName.Contains(query))
                .Select(reader => new { id = reader.Id, label = reader.FullName, label2 = reader.Email})
                .Take(10)
                .ToListAsync();

            return Json(readers);
        }


        [HttpGet]
        public async Task<IActionResult> SearchBooks(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return Json(new List<object>());

            var books = await _context.Books
                .Where(book => book.Title.Contains(query) || book.Author.Contains(query))
                .Where(book => book.IsAvailable.Equals(true))
                .Select(book => new { id = book.Id, label = book.Title, label2 = book.PublishedYear, label3 = book.Author })
                .Take(10)
                .ToListAsync();

            return Json(books);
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
            var query = _context.Loans
                .OrderByDescending(book => book.LoanDate)
                    //.ThenByDescending(book => book.ReturnDate)
                .Include(loan => loan.Book)
                .Include(loan => loan.Reader)
                .AsQueryable();

            if (isReturned.HasValue)
            {
                if (isReturned.Value == true)
                {
                    query = query.Where(loan => loan.ReturnDate != null);
                } 
                else
                {
                    query = query.Where(loan => loan.ReturnDate == null);
                }
            }

            if (id.HasValue && id.Value != Guid.Empty)
            {
                query = query.Where(loan => loan.ReaderId == id.Value);
            }

            if (!string.IsNullOrWhiteSpace(title))
            {
                query = query.Where(loan => loan.Book.Title.Contains(title));
            }

            var result = await query
                .Select(loan => new LoansViewModel
                {
                    Id = loan.Id,
                    BookId = loan.BookId,
                    ReaderId = loan.ReaderId,
                    LoanDate = loan.LoanDate,
                    ReturnDate = loan.ReturnDate,

                    Title = loan.Book.Title,
                    Reader = loan.Reader.FullName
                })
                .ToListAsync();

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

            var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == vm.BookId);

            vm.Title = book.Title;

            var reader = await _context.Readers.FirstOrDefaultAsync(r => r.Id == vm.ReaderId);

            vm.Reader = reader.FullName;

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
            var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == dto.BookId);

            var result = await _loanServices.Update(dto);
            book.IsAvailable = true;

            if (result == null)
            {
                return View();
            }

            return RedirectToAction("Loans");

        }
    }
}
