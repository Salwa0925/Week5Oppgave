using System;
using System.Collections.Generic;
using Microsoft.VisualBasic;
using System.IO.Compression;
using Generic.Enums;
using System.Drawing;
namespace Week5Oppgave.Generic;


public class Program
{
    

    public static void Main(string[] args)
    {
        Storage<string> stringStorage = new Storage<string>();
        stringStorage.AddClothes("Jeans");
        stringStorage.AddClothes("Shirt");
        stringStorage.AddClothes("Jacket");
        
    List<string> inStock = new List<string>();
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
            }
            Console.WriteLine (inStock.Count);
            
            foreach (var item in inStock)
                    Console.WriteLine(item);          
    }    
}


