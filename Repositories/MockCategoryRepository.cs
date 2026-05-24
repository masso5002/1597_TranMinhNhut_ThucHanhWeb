using System.Collections.Generic;
using System.Linq;
using WebBanHang.Models;

namespace WebBanHang.Repositories
{
    public class MockCategoryRepository : ICategoryRepository
    {
        private readonly List<Category> _categories;

        public MockCategoryRepository()
        {
            _categories = new List<Category>
            {
                new Category { Id = 1, Name = "VGA - Card màn hình" },
                new Category { Id = 2, Name = "CPU - Bộ vi xử lý" },
                new Category { Id = 3, Name = "Laptop & Macbook" },
                new Category { Id = 4, Name = "Màn hình máy tính" },
                new Category { Id = 5, Name = "Chuột & Bàn phím" }
            };
        }

        public IEnumerable<Category> GetAll()
        {
            return _categories;
        }

        public Category GetById(int id)
        {
            return _categories.FirstOrDefault(c => c.Id == id);
        }

        public void Add(Category category)
        {
            category.Id = _categories.Max(c => c.Id) + 1;
            _categories.Add(category);
        }

        public void Update(Category category)
        {
            var index = _categories.FindIndex(c => c.Id == category.Id);

            if (index != -1)
            {
                _categories[index] = category;
            }
        }

        public void Delete(int id)
        {
            var category = _categories.FirstOrDefault(c => c.Id == id);

            if (category != null)
            {
                _categories.Remove(category);
            }
        }
    }
}