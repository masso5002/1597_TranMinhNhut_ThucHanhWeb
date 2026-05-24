using System.Collections.Generic;
using System.Linq;
using WebBanHang.Models;

namespace WebBanHang.Repositories
{
    public class MockProductRepository : IProductRepository
    {
        private readonly List<Product> _products;

        public MockProductRepository()
        {
            _products = new List<Product>
            {
                new Product
                {
                    Id = 1,
                    Name = "Card màn hình Gainward GeForce RTX 5070 PYTHON III 12GB GDDR7",
                    Price = 21990000,
                    OldPrice = 22990000,
                    Description = "Gainward GeForce RTX 5070 PYTHON III 12GB GDDR7 là dòng card màn hình cao cấp sở hữu hệ thống tản nhiệt 3 quạt mạnh mẽ cùng kiến trúc NVIDIA Blackwell tiên tiến.",
                    ImageUrl = "/images/product-1.jpg",
                    CategoryId = 1,
                    Category = new Category { Id = 1, Name = "VGA - Card màn hình" }
                },
                new Product
                {
                    Id = 2,
                    Name = "CPU AMD Ryzen 7 9800X3D (8 nhân 16 luồng - Boost to 5.2 GHz - 104MB)",
                    Price = 14990000,
                    OldPrice = null,
                    Description = "AMD Ryzen 7 9800X3D là bộ vi xử lý gaming mạnh nhất thế giới hiện nay, vượt trội hoàn toàn so với các đối thủ cùng phân khúc nhờ kiến trúc Zen 5 kết hợp với công nghệ 3D V-Cache thế hệ thứ 2 đột phá.",
                    ImageUrl = "/images/product-2.jpg",
                    CategoryId = 2,
                    Category = new Category { Id = 2, Name = "CPU - Bộ vi xử lý" }
                },
                new Product
                {
                    Id = 3,
                    Name = "Laptop Asus ROG Zephyrus G16 GU605CR-QR265WS (RTX 5070Ti)",
                    Price = 77990000,
                    OldPrice = null,
                    Description = "Asus ROG Zephyrus G16 GU605CR-QR265WS là dòng laptop gaming AI cao cấp thuộc thế hệ mới, sở hữu cấu hình siêu khủng với vi xử lý Intel Core Ultra 9 285H, card đồ họa NVIDIA GeForce RTX 5070 Ti, bộ nhớ 32GB RAM, cùng ổ cứng 1TB SSD.",
                    ImageUrl = "/images/product-3.jpg",
                    CategoryId = 3,
                    Category = new Category { Id = 3, Name = "Laptop & Macbook" }
                },
                new Product
                {
                    Id = 4,
                    Name = "Màn hình Samsung OLED G8 G85SB LS34BG850SEXXV 34 inch",
                    Price = 30990000,
                    OldPrice = null,
                    Description = "Samsung Odyssey OLED G8 G85SB là dòng màn hình chơi game cong UltraWide cao cấp sử dụng công nghệ tấm nền QD-OLED đỉnh cao của Samsung.",
                    ImageUrl = "/images/product-4.jpg",
                    CategoryId = 4,
                    Category = new Category { Id = 4, Name = "Màn hình máy tính" }
                },
                new Product
                {
                    Id = 5,
                    Name = "Chuột Gaming không dây Logitech PRO X2 SUPERLIGHT",
                    Price = 4990000,
                    OldPrice = 6990000,
                    Description = "Logitech G PRO X2 SUPERLIGHT là dòng chuột gaming không dây phân khúc eSports siêu cao cấp mới nhất của Logitech.",
                    ImageUrl = "/images/product-5.jpg",
                    CategoryId = 5,
                    Category = new Category { Id = 5, Name = "Chuột & Bàn phím" }
                }
            };
        }

        public IEnumerable<Product> GetAll()
        {
            return _products;
        }

        public Product GetById(int id)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }

        public void Add(Product product)
        {
            product.Id = _products.Any() ? _products.Max(p => p.Id) + 1 : 1;
            GanCategoryChoProduct(product);
            _products.Add(product);
        }

        public void Update(Product product)
        {
            var index = _products.FindIndex(p => p.Id == product.Id);

            if (index != -1)
            {
                GanCategoryChoProduct(product);
                _products[index] = product;
            }
        }

        public void Delete(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);

            if (product != null)
            {
                _products.Remove(product);
            }
        }

        private void GanCategoryChoProduct(Product product)
        {
            if (product.CategoryId == 1)
                product.Category = new Category { Id = 1, Name = "VGA - Card màn hình" };
            else if (product.CategoryId == 2)
                product.Category = new Category { Id = 2, Name = "CPU - Bộ vi xử lý" };
            else if (product.CategoryId == 3)
                product.Category = new Category { Id = 3, Name = "Laptop & Macbook" };
            else if (product.CategoryId == 4)
                product.Category = new Category { Id = 4, Name = "Màn hình máy tính" };
            else if (product.CategoryId == 5)
                product.Category = new Category { Id = 5, Name = "Chuột & Bàn phím" };
        }
    }
}