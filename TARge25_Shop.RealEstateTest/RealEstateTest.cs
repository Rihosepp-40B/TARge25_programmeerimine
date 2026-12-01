using TARge25_Shop.Core.Dto;
using TARge25_Shop.Core.ServiceInterface;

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
        public async Task Should_GetDeleteDataById_WhenDeletingRealEstate()
        {
            //Arrange
            RealEstateDto dto = MockRealEstateData();

            //Act
            var createResult = await Svc<IRealEstateServices>().Create(dto);
            var deleteResult = await Svc<IRealEstateServices>().Delete((Guid)createResult.Id);

            //Assert
            Assert.NotNull(createResult);
            Assert.Equal(createResult.Id, deleteResult.Id);
        }

        [Fact]
        //Teha Delete 2 ja Assert.NotEqual
        //Ei kustuta valet ankeeti
        public async Task ShouldNot_GetOtherRealEstateDataById_WhenDeleting()
        {
            //Arrange
            RealEstateDto dto = MockRealEstateData();

            //Act
            var createFirst = await Svc<IRealEstateServices>().Create(dto);
            var createSecond = await Svc<IRealEstateServices>().Create(dto);
            var deleteResult = await Svc<IRealEstateServices>().Delete((Guid)createFirst.Id);

            //Assert
            Assert.NotNull(deleteResult);
            Assert.NotEqual(createSecond.Id, deleteResult.Id);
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
    }
}
