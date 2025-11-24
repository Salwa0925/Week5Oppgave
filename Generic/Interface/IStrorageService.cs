using System;

namespace Week5Oppgave.Generic.Interface;

public interface IStorageService<T>
{
    void AddPrice(T price);

    void CountAmountOfItems(T amount);

    T GetTotalPrice();  
}
