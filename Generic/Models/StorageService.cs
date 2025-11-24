using System;
using System.Numerics;
using System.Reflection.Metadata;
using Generic.Interface;
using Week5Oppgave.Generic.Interface;
using Week5Oppgave.Generic.Models;

namespace Generic.Models;

public class ProductPriceHandler<T> where T : ICharacteristics
{
    public int CalculatePriceForProduct<T>(T Product, string productType) where T : ICharacteristics
    {
        var totalPrice = 0;

        totalPrice += productType switch
        {
            "jeans" => 500,
            "hat" => 300,
            "jacket" => 800,

            _ => throw new ArgumentException("Unknown product type")
        };
        

        totalPrice += Product.Colors switch
        {
            Week5Oppgave.Generic.Enums.ClothesColors.Black => 75,
            Week5Oppgave.Generic.Enums.ClothesColors.Red => 100,
            Week5Oppgave.Generic.Enums.ClothesColors.Blue => 200,
            Week5Oppgave.Generic.Enums.ClothesColors.Yellow => 50,
            Week5Oppgave.Generic.Enums.ClothesColors.Green => 50,
            Week5Oppgave.Generic.Enums.ClothesColors.White => 75,
            _ => throw new ArgumentException("Unknown color")

        };
        return totalPrice;


    }

}
