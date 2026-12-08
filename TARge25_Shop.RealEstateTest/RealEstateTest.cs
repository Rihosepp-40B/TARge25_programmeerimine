using Microsoft.EntityFrameworkCore;
using TARge25_Shop.Core.Domain;
using TARge25_Shop.Core.Dto;
using TARge25_Shop.Core.ServiceInterface;
using TARge25_Shop.Data;

namespace TARge25_Shop.RealEstateTest
{
    public class RealEstateTest : TestBase
    {
        [Fact]
        public async Task ShouldNot_AddEmptyRealEstate_WhenReturnResult()
        {
            //Arrange
            RealEstateDto dto = new()
            {
                Area = 120.5,
                Location = "Test Location",
                RoomNumber = 1,
                BuildingType = "House",
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now,
            };
            //Act
            var result = await Svc<IRealEstateServices>().Create(dto);

            //Assert
            Assert.NotNull(result);
        }

        [Fact]
        //Testime detailASync, Ei leia andmebaasist ülesse ankeeti
        public async Task ShouldNot_GetRealEstateById_WhenReturnNotEqual()
        {
            //Arrange
            RealEstateDto dto = MockRealEstateData();
            var firstDto = await Svc<IRealEstateServices>().Create(dto);
            var secondDto = await Svc<IRealEstateServices>().Create(dto);

            //Act
            var seekResult = await Svc<IRealEstateServices>().DetailAsync((Guid)secondDto.Id);

            //Assert
            Assert.NotNull(seekResult);
            Assert.NotEqual(seekResult.Id, firstDto.Id);
        }

        [Fact]
        //DetailAsync testida ja kasutada Assert.Equal
        public async Task Should_GetRealEstateById_WhenReturnEqual()
        {
            //Arrange
            RealEstateDto dto = MockRealEstateData();
            var firstDto = await Svc<IRealEstateServices>().Create(dto);

            //Act
            var seekResult = await Svc<IRealEstateServices>().DetailAsync((Guid)firstDto.Id);

            //Assert
            Assert.NotNull(seekResult);
            Assert.Equal(seekResult.Id, firstDto.Id);
        }

        [Fact]
        //Teha Delete testimine ja Assert.Equal
        public async Task Should_DeleteRealEstateById_WhenIdReturnsEqual()
        {
            //Arrange
            RealEstateDto dto = MockRealEstateData();

            //Act
            var first = await Svc<IRealEstateServices>().Create(dto);

            var deleteData = await Svc<IRealEstateServices>().Delete((Guid)first.Id);

            var details1 = await Svc<IRealEstateServices>().DetailAsync((Guid)first.Id);

            //Assert
            Assert.NotNull(first);
            Assert.Equal(first.Id, deleteData.Id);
            Assert.Null(details1);
        }

        [Fact]
        //Teha Delete 2 ja Assert.NotEqual
        //Ei kustuta valet ankeeti
        public async Task ShouldNot_DeleteRealEstate_WhenDeletingOtherById()
        {
            //Arrange
            RealEstateDto dto = MockRealEstateData();

            //Act
            var first = await Svc<IRealEstateServices>().Create(dto);
            var second = await Svc<IRealEstateServices>().Create(dto);

            var deleteData = await Svc<IRealEstateServices>().Delete((Guid)first.Id);

            var details1 = await Svc<IRealEstateServices>().DetailAsync((Guid)first.Id);
            var details2 = await Svc<IRealEstateServices>().DetailAsync((Guid)second.Id);

            //Assert
            Assert.NotNull(first);
            Assert.NotEqual(second.Id, deleteData.Id);
            Assert.Null(details1);
            Assert.NotNull(details2);
        }

        [Fact]
        // Create testimine, aga NULL väärtustega sisestatud andmed
        //BuildingType ja location tuleb korda teha
        public async Task ShouldNot_AddRealEstate_WhenInputIsNull()
        {
            //Arrange, Act
            var result = MockRealEstateNullData();

            //Assert
            await Assert.ThrowsAsync<DbUpdateException>( () => Svc<IRealEstateServices>().Create(result));
        }

        [Fact]
        public async Task Should_AddValidRealEstate_WhenDataTypeIsValid()
        {
            //Arrange
            RealEstateDto dto = MockRealEstateData();

            //Act
            var result = await Svc<IRealEstateServices>().Create(dto);

            //IsType kasutada RoomNumber, Location ja CreatedAt
            Assert.IsType<int>(result.RoomNumber);
            Assert.IsType<string>(result.Location);
            Assert.IsType<DateTime>(result.CreatedAt);
        }

        [Fact]
        public async Task Should_DeleteRelatedImages_WhenDeleteRealEstate()
        {
            //arrange
            var dto = MockRealEstateData();
            var created = await Svc<IRealEstateServices>().Create(dto);
            //Lisate ankeedi DB ja alles siis lisanduvad pildid ankeedile juurde
            var db = Svc<TARge25_ShopContext>();
            db.FileToDatabases.Add(new FileToDatabase
            {
                Id = Guid.NewGuid(),
                RealEstateId = created.Id,
                ImageTitle = "something.jpg",
                ImageData = new byte[] { 1, 2, 3 }
            });
            await db.SaveChangesAsync();

            //act
            //Kustutatame ankeedi koos piltidega ära
            await Svc<IRealEstateServices>().Delete((Guid)created.Id);

            //Assert kontrolib kas see on ära kustutatud
            var leftovers = db.FileToDatabases.Where(x => x.RealEstateId == created.Id).ToList();

            Assert.Empty(leftovers);
        }

        [Theory]
        [InlineData(55.3, 2, "Tallinn", "Appartment")]
        [InlineData(120.0, 4, "Tartu", "House")]
        public async Task Should_CreateRealEstate_WithProvidedValues(double area, int roomNumber, string location, string buildingType)
        {
            //Arrange
            var dto = new RealEstateDto
            {
                Area = area,
                RoomNumber = roomNumber,
                Location = location,
                BuildingType = buildingType
            };

            //Act
            var result = await Svc<IRealEstateServices>().Create(dto);

            //assert
            Assert.NotNull(result);
            Assert.Equal(area, result.Area);
            Assert.Equal(roomNumber, result.RoomNumber);
            Assert.Equal(buildingType, result.BuildingType);
            Assert.InRange(result.RoomNumber, 1, 20);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task Should_ReturnRealEstate_WhenSearchById(bool objectExists)
        {
            //arrange
            Guid id;

            if (objectExists)
            {
                var created = await Svc<IRealEstateServices>().Create(
                    new RealEstateDto
                    {
                        Area = 75.0,
                        RoomNumber = 3,
                        Location = "Asd",
                        BuildingType = "House"
                    });

                id = (Guid)created.Id;
            }
            else
            {
                id = Guid.NewGuid();
            }

            //Act
            var result = await Svc<IRealEstateServices>().DetailAsync(id);

            //Assert
            if (objectExists)
            {
                Assert.NotNull(result);
                Assert.Equal(id, result.Id);
            }
            else
            {
                Assert.Null(result);
            }            
        }

        private RealEstateDto MockRealEstateData()
        {
            return new RealEstateDto
            {
                Area = 120.5,
                Location = "Test Location",
                RoomNumber = 1,
                BuildingType = "House",
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now,
            };
        }

        private RealEstateDto MockRealEstateNullData()
        {
            return new RealEstateDto
            {
                Area = null,
                Location = null,
                RoomNumber = 0,
                BuildingType = null,
                CreatedAt = null,
                ModifiedAt = null,
            };
        }
    }
}
