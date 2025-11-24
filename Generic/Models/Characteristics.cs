using System;
using System.Drawing;
using Generic.Interface;
using Week5Oppgave.Generic.Enums;



namespace Week5Oppgave.Generic.Models;

public class Characteristics : ICharacteristics
{
    public ClothesColors Color;
    public ClothesShape Shapes;
    public ClothesSize Sizes;

    ClothesColors ICharacteristics.Colors
    { 
        get => Color;
        set => Color = value; 
    }
     ClothesShape ICharacteristics.Shape
    {
        get => Shapes;
        set => Shapes = value; 
    }

    ClothesSize ICharacteristics.Size
    {
        get => Sizes;
        set => Sizes = value; 
    }

}
