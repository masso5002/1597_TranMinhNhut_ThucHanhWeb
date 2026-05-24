using System.Collections.Generic;
using WebBanHang.Models;

namespace WebBanHang.Repositories
{
    public interface ICategoryRepository
    {
        IEnumerable<Category> GetAll();

        Category GetById(int id);

        void Add(Category category);

        void Update(Category category);

        void Delete(int id);
    }
}