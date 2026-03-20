using System.Collections.Generic;

namespace PonyTest.Models;

public interface IRepository<T> where T : class
{
    List<T> GetAll();
    void Insert(T entity);
    bool Update(T entity);
    bool Delete(T entity);
    
}