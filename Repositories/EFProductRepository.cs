using Microsoft.EntityFrameworkCore;
using WebBanHang.Data;
using WebBanHang.Models;

namespace WebBanHang.Repositories
{
    public class EFProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _context;

        public EFProductRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Product> GetAll()
{
    return _context.Products
        .AsNoTracking()
        .Include(p => p.Category)
        .Include(p => p.Images)
        .ToList();
}

public Product? GetById(int id)
{
    return _context.Products
        .AsNoTracking()
        .Include(p => p.Category)
        .Include(p => p.Images)
        .FirstOrDefault(p => p.Id == id);
}

    
        public void Add(Product product)
        {
            _context.Products.Add(product);
            _context.SaveChanges();
        }

        public void Update(Product product)
        {
            _context.Products.Update(product);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var product = _context.Products.Find(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
            }
        }
    }
}
