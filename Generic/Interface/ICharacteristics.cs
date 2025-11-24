using System;
using Week5Oppgave.Generic.Enums;

namespace Generic.Interface;

public interface ICharacteristics
{
    ClothesColors Colors {get; set;}

    ClothesShape Shape {get; set;}

    ClothesSize Size {get; set;}
    
}
