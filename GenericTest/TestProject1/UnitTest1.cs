using System;
using Week5Oppgave.Generic;
using Week5Oppgave.Generic.Models;
using Week5Oppgave.Generic.Enums;
using Week5Oppgave.Generic.Interface;
using System.Threading.Tasks;
using System.Drawing;
using Generic.Models;

namespace TestProject1;

public class UnitTest1
{
    [Fact]
    public void Test_AddingItemToCollection_ReturnsSameItemReference_WhenPopped()
    {
        //Arrange

        var storage = new Storage<string>("Socks");

        //Act
        var item = storage.AddClothes;

        //Assert

        Assert.Equal(item, storage.AddClothes);
            
    }

    [Fact]
    public void Test_AddingItemToCollection_CollectionNowIncludesItem()
    {
        //Arrange

        var storage = new Storage<string>();

        //Act

        var item = "Hat";

        storage.AddClothes(item);

        //Assert
        Assert.Contains(item, storage.GetClothes());
    }
        [Fact]
    public void Test_Null_CollectionCanNotBeEmpty()
    {
        //Arrange

        var storage = new Storage<string>();

        //Act

        var item = "";

        //Assert
        Assert.Throws<ArgumentException>(() => storage.AddClothes(item));
    }

    [Fact]
    public void Test_AddingNumbersToCollection_CollectionNowIncludesNumbers()
    {
        //Arrange

        var storage = new Storage<int>();

        //Act

        var item = 1;

        storage.AddClothes(item);

        //Assert
        Assert.Contains(item, storage.GetClothes());            
    }

    [Fact]
    public void Test_AddCharacteristicsToItem()
    {
        // Act
        Storage<Characteristics> characteristics = new Storage<Characteristics>();
            var clotheOne = new Characteristics();
            

        characteristics.AddClothes(clotheOne);
        // Assert
        Assert.Equal(clotheOne, characteristics.GetClothes().First());
    }

    [Fact]
    public void Test_UnidentifedItemsCanNotBEPriced()
    {
        
        // Arrange
        var handler = new ProductPriceHandler<Characteristics>();
        var characteristics = new Characteristics
      { Color = ClothesColors.Blue };
        // Act + Assert
        Assert.Throws<ArgumentException>(() =>
        handler.CalculatePriceForProduct(characteristics, "unknown-item"));
    }
    

}

