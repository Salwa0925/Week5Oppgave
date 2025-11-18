using System;

namespace Generic.Interface;

public interface IStorageService<T>
{
    void AddPrice(T price);
    void CountAmount();
    void GetTotalPrice();

}
