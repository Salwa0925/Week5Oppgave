using System;
using System.Collections.Generic;
using Microsoft.VisualBasic;
using System.IO.Compression;
using Week5Oppgave.Generic.Enums;
using System.Drawing;
using System.Net.Http.Headers;
using Spectre.Console;
using Generic.Interface;
using Generic.Models;


namespace Week5Oppgave.Generic.Models;


public class Program
{
    

    public static void Main(string[] args)
    {
        Storage<(string, ICharacteristics)> stringStorage = new Storage<(string, ICharacteristics)>();
        stringStorage.AddClothes(("Jeans", new Characteristics
        {
            Color = ClothesColors.Blue,
            Shapes = ClothesShape.flare,
            Sizes = ClothesSize.Medium
        }
        ));
        stringStorage.AddClothes(("Hat", new Characteristics
        {
            Color = ClothesColors.Red,
            Shapes = ClothesShape.slim,
            Sizes = ClothesSize.Medium
        }
        ));
        stringStorage.AddClothes(("Jacket", new Characteristics
        {
            Color = ClothesColors.Black,
            Shapes = ClothesShape.straight,
            Sizes = ClothesSize.Large
        }
        ));

        var item = stringStorage.GetClothes();
        var inStock = new List<string>();
        var priceHandler = new ProductPriceHandler<Characteristics>();

        var totalPrice = new List<int>();

        foreach (var (product, characteristics) in item)
        {
            int price = priceHandler.CalculatePriceForProduct(characteristics, product.ToLower());
            totalPrice.Add(price);
            string itemDescription = $"{product} {characteristics.Colors} {characteristics.Size} {characteristics.Shape} {price}";
            inStock.Add(itemDescription);
        }
        
        var table = new Table();
            table.Expand(); 

            table.AddColumn(new TableColumn("Item").Width(20).NoWrap());
            table.AddColumn(new TableColumn("ClothesColor").Width(30).NoWrap());
            table.AddColumn(new TableColumn("ClothesSize").Width(30).NoWrap());
            table.AddColumn(new TableColumn("ClothesShape").Width(30).NoWrap());
            table.AddColumn(new TableColumn("Price in NOK").Width(30).NoWrap());
            

        for (int i = 0; i < inStock.Count; i++)
        {
            var parts = inStock[i].Split(' ');
            table.AddRow(
                $"[bold]{parts[0]}[/]",
                $"[bold]{parts[1]}[/]",
                $"[bold]{parts[2]}[/]",
                $"[bold]{parts[3]}[/]",
                $"[bold]{totalPrice[i]} NOK[/]"
            );
        }
                AnsiConsole.Write(table);
        
        
  /*  List<string> inStock = new List<string>();
      foreach (string item in stringStorage.GetClothes())
            {
                foreach (var colorValue in Enum.GetValues(typeof(ClothesColors)))
                    {
                        foreach (var sizeValue in Enum.GetValues(typeof(ClothesSize)))
                            {
                                foreach ( var shapeValue in Enum.GetValues(typeof(ClothesShape)))
                                    {
                                            var itemDescription = $"{item} {colorValue} {sizeValue} {shapeValue}";

                                            inStock.Add(itemDescription);

                                        
                                    }
                            }
                    }                           
            }*/
           // Console.WriteLine (inStock.Count);
            


    }
}

