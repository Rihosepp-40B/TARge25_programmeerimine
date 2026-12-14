using TARge25_Shop.Core.Dto.Library;
using TARge25_Shop.Core.ServiceInterface.ILibrary;
using TARge25_Shop.Data;

namespace TARge25_Shop.LibraryTest
{
    public class LibraryTest : TestBase
    {
        [Fact]
        // X1
        public async Task Should_GetIsAvailableTrue_WhenCreateBook()
        {
            // Arrange
            BookDto dto = new()
            {
                Title = "TestBook",
                Author = "Book Test",
                PublishedYear = 2000
            };

            // Act
            var book = await Svc<IBookServices>().Create(dto);

            // Assert
            Assert.NotNull(book);
            Assert.Equal(book.Title, dto.Title);
            Assert.True(book.IsAvailable);
        }

        [Fact]
        // X2
        public async Task Should_GetBooksByYear_WhenSearching()
        {
            // Arrange
            BookDto dtoA = MockBookDataA();
            BookDto dtoB = MockBookDataB();
            BookDto dtoC = MockBookDataC();

            var bookA = await Svc<IBookServices>().Create(dtoA);
            var bookB = await Svc<IBookServices>().Create(dtoB);
            var bookC = await Svc<IBookServices>().Create(dtoC);

            // Act
            BookDto searchData = new()
            {
                PublishedYear = 2020,
            };
            var result = await Svc<IBookServices>().GetBooksAsync(searchData);

            // Assert
            Assert.Equal(result[0].PublishedYear, 2020);
            Assert.NotEqual(result[0].PublishedYear, 2010);
            Assert.Equal(result[1].PublishedYear, 2020);
            Assert.Throws<ArgumentOutOfRangeException>(() => result[2]);
        }

        [Fact]
        // X3
        public async Task Should_GetBooksByTitle_WhenCorrectSearchData()
        {
            // Arrange
            BookDto dtoA = MockBookDataA();
            BookDto dtoB = MockBookDataB();
            BookDto dtoC = MockBookDataC();

            var bookA = await Svc<IBookServices>().Create(dtoA);
            var bookB = await Svc<IBookServices>().Create(dtoB);
            var bookC = await Svc<IBookServices>().Create(dtoC);

            //Act
            BookDto searchData = new()
            {
                Title = "Andmebaaside alused"
            };
            var result = await Svc<IBookServices>().GetBooksAsync(searchData);

            // Assert
            Assert.NotEmpty(result);
            Assert.Equal(result[0].Title, "Andmebaaside alused");
            Assert.NotEqual(result[0].Title, "Tarkvara testimine");
            Assert.Throws<ArgumentOutOfRangeException>(() => result[1]);
        }

        [Fact]
        // X3.2
        public async Task ShouldNot_GetBooksByTitle_WhenInCorrectSearchData()
        {
            // Arrange
            BookDto dtoA = MockBookDataA();
            BookDto dtoB = MockBookDataB();
            BookDto dtoC = MockBookDataC();

            var bookA = await Svc<IBookServices>().Create(dtoA);
            var bookB = await Svc<IBookServices>().Create(dtoB);
            var bookC = await Svc<IBookServices>().Create(dtoC);

            //Act
            BookDto searchData = new()
            {
                Title = "Andmebaaside alused222"
            };
            var result = await Svc<IBookServices>().GetBooksAsync(searchData);

            // Assert            
            Assert.Empty(result);
        }

        [Fact]
        // X4
        public async Task Should_GetActiveLoan_WhenReturnDateIsNull()
        {
            // Arrange
            BookDto dtoB = MockBookDataB();

            var bookB = await Svc<IBookServices>().Create(dtoB);

            ReaderDto readerDtoA = MockActiveReaderA();

            var readerA = await Svc<IReaderServices>().Create(readerDtoA);

            LoanDto loanDtoA = new LoanDto
            {
                ReaderId = readerA.Id,
                BookId = bookB.Id,
                BookTitle = bookB.Title
            };

            var loanA = await Svc<ILoanServices>().Create(loanDtoA);

                //Filtrid
                string title = "";
                Guid readerId = Guid.Empty;
                bool isReturned = false;

            // Act
            var result = await Svc<ILoanServices>().GetLoansAsync(title, readerId, isReturned);

            // Assert
            Assert.NotNull(loanA);
            Assert.Null(loanA.ReturnDate);
            Assert.NotEmpty(result);
            Assert.Equal(result[0].BookTitle, loanA.Book.Title);
        }

        [Fact]
        // X4.2
        public async Task ShouldNot_GetActiveLoan_WhenLoanIsReturned()
        {
            // Arrange
            BookDto dtoB = MockBookDataB();

            var bookB = await Svc<IBookServices>().Create(dtoB);

            ReaderDto readerDtoA = MockActiveReaderA();

            var readerA = await Svc<IReaderServices>().Create(readerDtoA);

            LoanDto loanDtoA = new LoanDto
            {
                ReaderId = readerA.Id,
                BookId = bookB.Id,
                BookTitle = bookB.Title
            };

            var loanA = await Svc<ILoanServices>().Create(loanDtoA);
            LoanDto returnDtoA = new LoanDto
            {
                Id = loanA.Id,
            };
            var initialReturnDate = loanA.ReturnDate;
            await Svc<ILoanServices>().ReturnLoanAsync(returnDtoA);

            //Filtrid
            string title = "";
            Guid readerId = Guid.Empty;
            bool isReturned = false;


            // Act
            var result = await Svc<ILoanServices>().GetLoansAsync(title, readerId, isReturned);

            // Assert
            Assert.NotNull(loanA);
            Assert.Null(initialReturnDate);
            Assert.NotNull(loanA.ReturnDate);
            Assert.Empty(result);
        }

        [Fact]
        // X5
        public async Task Should_GetNewBookTitle_WhenUpdatingTitle()
        {
            // Arrange
            BookDto dtoA = MockBookDataA();

            var bookA = await Svc<IBookServices>().Create(dtoA);

            Svc<TARge25_ShopContext>().ChangeTracker.Clear();

            // Act
            BookDto newDtoA = new()
            {
                Id = bookA.Id,
                Title = "New Title",
                Author = bookA.Author,
                PublishedYear = bookA.PublishedYear,
                IsAvailable = bookA.IsAvailable,
            };

            await Svc<IBookServices>().Update(newDtoA);

            var result = await Svc<IBookServices>().DetailAsync(bookA.Id);

            //Arrange
            Assert.Equal(result.Id, bookA.Id);
            Assert.Equal(result.Title, newDtoA.Title);
            Assert.NotEqual(result.Title, bookA.Title);
        }

        [Fact]
        // X6
        public async Task Should_ReturnIsAvalableTrue_WhenReturnDateIsSet()
        {
            // Arrange
            BookDto dtoB = MockBookDataB();

            var bookB = await Svc<IBookServices>().Create(dtoB);

            ReaderDto readerDtoA = MockActiveReaderA();

            var readerA = await Svc<IReaderServices>().Create(readerDtoA);

            LoanDto loanDtoA = new LoanDto
            {
                ReaderId = readerA.Id,
                BookId = bookB.Id,
                LoanDate = DateTime.Now,
            };

            var loanA = await Svc<ILoanServices>().Create(loanDtoA);
            Svc<TARge25_ShopContext>().ChangeTracker.Clear();

            // Act
            LoanDto returnDtoA = new LoanDto
            {
                Id = loanA.Id,
                ReaderId = loanA.ReaderId,
                BookId = loanA.BookId,
                LoanDate = loanA.LoanDate
            };

            await Svc<ILoanServices>().ReturnLoanAsync(returnDtoA);

            var result = await Svc<ILoanServices>().DetailAsync(loanA.Id);

            // Assert
            Assert.NotNull(loanA);
            Assert.NotNull(result);
            Assert.Null(loanA.ReturnDate);
            Assert.NotNull(result.ReturnDate);
            Assert.False(loanA.Book.IsAvailable);
            Assert.True(result.Book.IsAvailable);
        }

        [Fact]
        // X7
        public async Task Should_FindReader_WhenCreated()
        {
            // Arrange
            ReaderDto readerDtoA = MockActiveReaderA();

            var readerA = await Svc<IReaderServices>().Create(readerDtoA);
            Svc<TARge25_ShopContext>().ChangeTracker.Clear();

            // Act
            string query = "Kari Kask";

            var readers = await Svc<IReaderServices>().SearchAsync(query);

            // Assert
            Assert.Equal(readers[0].FullName, readerDtoA.FullName);
        }

        [Fact]
        // X8
        public async Task ShouldNot_DeleteBook_WhenBookHasActiveLoan()
        {
            // Arrange
            BookDto dtoB = MockBookDataB();

            var bookB = await Svc<IBookServices>().Create(dtoB);

            ReaderDto readerDtoA = MockActiveReaderA();

            var readerA = await Svc<IReaderServices>().Create(readerDtoA);

            LoanDto loanDtoA = new LoanDto
            {
                ReaderId = readerA.Id,
                BookId = bookB.Id,
                BookTitle = bookB.Title
            };

            var loanA = await Svc<ILoanServices>().Create(loanDtoA);
            Svc<TARge25_ShopContext>().ChangeTracker.Clear();

            // Act
            await Svc<IBookServices>().Delete(bookB.Id);

            var result = await Svc<IBookServices>().DetailAsync(bookB.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(result.Id, bookB.Id);
            Assert.False(result.IsAvailable);
            Assert.Null(loanA.ReturnDate);
        }

        [Fact]
        // X8.2
        public async Task Should_DeleteBook_WhenBookHasActiveLoan()
        {
            // Arrange
            BookDto dtoB = MockBookDataB();

            var bookB = await Svc<IBookServices>().Create(dtoB);

            ReaderDto readerDtoA = MockActiveReaderA();

            var readerA = await Svc<IReaderServices>().Create(readerDtoA);

            LoanDto loanDtoA = new LoanDto
            {
                ReaderId = readerA.Id,
                BookId = bookB.Id,
                BookTitle = bookB.Title
            };

            var loanA = await Svc<ILoanServices>().Create(loanDtoA);
            Svc<TARge25_ShopContext>().ChangeTracker.Clear();

            // Act
            LoanDto returnDtoA = new LoanDto
            {
                Id = loanA.Id,
                ReaderId = loanA.ReaderId,
                BookId = loanA.BookId,
                LoanDate = loanA.LoanDate
            };

            var returnedLoan = await Svc<ILoanServices>().ReturnLoanAsync(returnDtoA);
            var isAvailable = returnedLoan.Book.IsAvailable;
            var returnDate = returnedLoan.ReturnDate;

            await Svc<IBookServices>().Delete(bookB.Id);

            var result = await Svc<IBookServices>().DetailAsync(bookB.Id);

            // Assert
            Assert.Null(result);
            Assert.True(isAvailable);
            Assert.NotNull(returnDate);
        }

        [Fact]
        // X9
        public async Task Should_GetReadersAllLoans_WhenLookingReaderBy()
        {
            // Arrange
            ReaderDto readerDtoA = MockActiveReaderA();
            var readerA = await Svc<IReaderServices>().Create(readerDtoA);

            BookDto dtoB = MockBookDataB();
            var bookB = await Svc<IBookServices>().Create(dtoB);
            BookDto dtoA = MockBookDataA();
            var bookA = await Svc<IBookServices>().Create(dtoA);

            ReaderDto readerDtoB = MockReader();
            var readerB = await Svc<IReaderServices>().Create(readerDtoB);         

            BookDto dtoC = MockBookDataC();
            var bookC = await Svc<IBookServices>().Create(dtoC);
            BookDto dtoD = MockBookDataC();
            var bookD = await Svc<IBookServices>().Create(dtoD);

            LoanDto loanDtoA = new LoanDto
            {
                ReaderId = readerA.Id,
                BookId = bookA.Id,
                BookTitle = bookA.Title
            };
            LoanDto loanDtoB = new LoanDto
            {
                ReaderId = readerA.Id,
                BookId = bookB.Id,
                BookTitle = bookB.Title
            };
            LoanDto loanDtoC = new LoanDto
            {
                ReaderId = readerB.Id,
                BookId = bookC.Id,
                BookTitle = bookC.Title
            };
            LoanDto loanDtoD = new LoanDto
            {
                ReaderId = readerB.Id,
                BookId = bookC.Id,
                BookTitle = bookC.Title
            };

            var loanA = await Svc<ILoanServices>().Create(loanDtoA);
            var loanB = await Svc<ILoanServices>().Create(loanDtoB);
            var loanC = await Svc<ILoanServices>().Create(loanDtoC);
            var loanD = await Svc<ILoanServices>().Create(loanDtoD);
            Svc<TARge25_ShopContext>().ChangeTracker.Clear();

            LoanDto returnDtoA = new LoanDto
            {
                Id = loanA.Id,
                ReaderId = loanA.ReaderId,
                BookId = loanA.BookId,
                LoanDate = loanA.LoanDate
            };

            await Svc<ILoanServices>().ReturnLoanAsync(returnDtoA);

            LoanDto returnDtoC = new LoanDto
            {
                Id = loanC.Id,
                ReaderId = loanC.ReaderId,
                BookId = loanC.BookId,
                LoanDate = loanC.LoanDate
            };
            await Svc<ILoanServices>().ReturnLoanAsync(returnDtoA);

            // Act

            //Filtrid
            string title = "";
            Guid readerId = readerA.Id;
            bool isReturned = false;

            // Act
            var result = await Svc<ILoanServices>().GetLoansAsync(title, readerId, isReturned);

            isReturned = true;

            var result2 = await Svc<ILoanServices>().GetLoansAsync(title, readerId, isReturned);

            // Assert
            Assert.Equal(result.Count(), 1);
            Assert.Equal(result2.Count(), 1);
            foreach (LoanDto loan in result)
            {
                Assert.Equal(loan.ReaderId, readerA.Id);
                Assert.Null(loan.ReturnDate);
            }
            foreach (LoanDto loan in result2)
            {
                Assert.Equal(loan.ReaderId, readerA.Id);
                Assert.NotNull(loan.ReturnDate);
            }
        }

        [Fact]
        // X10
        public async Task Should_GetBooksByAuthor_WhenCorrectData()
        {
            // Arrange
            BookDto dtoB = MockBookDataB();
            var bookB = await Svc<IBookServices>().Create(dtoB);
            BookDto dtoA = MockBookDataA();
            var bookA = await Svc<IBookServices>().Create(dtoA);

            //Act
            BookDto searchData = new()
            {
                Author = "Mari Tamm",
            };

            var result = await Svc<IBookServices>().GetBooksAsync(searchData);

            // Assert

            Assert.NotEmpty(result);
            Assert.Equal(result[0].Author, bookA.Author);
            Assert.NotEqual(result[0].Author, bookB.Author);
            Assert.Throws<ArgumentOutOfRangeException>(() => result[1]);
        }


        // Abimeetoid

        private BookDto MockBookDataA()
        {
            return new BookDto
            {
                Title = "Tarkvara testimine",
                Author = "Mari Tamm",
                PublishedYear = 2020
            };
        }

        private BookDto MockBookDataB()
        {
            return new BookDto
            {
                Id = Guid.Parse("13b2f08c-925b-49e2-b479-af1de81cbfd4"),
                Title = "Andmebaaside alused",
                Author = "Jaan Kask",
                PublishedYear = 2010,
            };
        }

        private BookDto MockBookDataC()
        {
            return new BookDto
            {
                Title = "Veebirakendused",
                Author = "Liis Saar",
                PublishedYear = 2020
            };
        }

        private ReaderDto MockActiveReaderA()
        {
            return new ReaderDto
            {
                Id = Guid.Parse("be92f016-4b42-4bba-8b07-986a64fdb51e"),
                FullName = "Kari Kask",
                Email = "kari.kask@example.test"
            };
        }

        private ReaderDto MockReader()
        {
            return new ReaderDto
            {
                FullName = "Aivo Puu",
                Email = "aivo.puu@example.test"
            };
        }
    }
}
