using System;
using System.IO.Compression;
using System.Collections.Generic;
namespace Week5Oppgave.Generic.Interface;



interface IStorage<T>
{
    void AddClothes(T clothes);
    public List<T> GetClothes();

}