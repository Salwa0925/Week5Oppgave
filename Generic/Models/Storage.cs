using System;
using System.IO.Compression;
using System.Collections.Generic;
using System.Drawing;
namespace Week5Oppgave.Generic;

public class Storage<T> : IStorage<T>

{

    private List<T> clothes = new List<T>();

    public Storage()
    {
        clothes = new List<T>();
     
    }
    public void AddClothes(T clothe)
    {
        clothes.Add(clothe);
    }
    public List<T> GetClothes()
    {
        return clothes;
    }

   
}


