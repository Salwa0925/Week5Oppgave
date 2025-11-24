using System;
using System.IO.Compression;
using System.Collections.Generic;
using Week5Oppgave.Generic.Interface;
namespace Week5Oppgave.Generic.Models;

public class Storage<T> : IStorage<T>

{

    private List<T> clothes;

    public Storage()
    {
        clothes = new List<T>();
    }
    public Storage(T obj)
    {
        clothes = [obj];
    }
    public void AddClothes(T? clothe)
    {
        if (clothe == null)
        {
            throw new ArgumentException($"{clothe} can not be null");
        }
        if (clothe.Equals(""))
        {
            throw new ArgumentException("Item can not be empty");
        }
        clothes.Add(clothe);
    }
    public List<T> GetClothes()
    {
        return clothes;
    }

   
}


