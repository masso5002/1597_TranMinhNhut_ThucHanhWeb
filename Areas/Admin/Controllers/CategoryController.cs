using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using WebBanHang.Models;
using WebBanHang.Repositories;
using System;
using System.Linq;

namespace WebBanHang.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CategoryController : Controller
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IProductRepository _productRepository;

        public CategoryController(ICategoryRepository categoryRepository, IProductRepository productRepository)
        {
            _categoryRepository = categoryRepository;
            _productRepository = productRepository;
        }

        // GET: /Admin/Category
        public IActionResult Index()
        {
            var categories = _categoryRepository.GetAll();
            return View(categories);
        }

        // GET: /Admin/Category/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Admin/Category/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Category category)
        {
            if (ModelState.IsValid)
            {
                _categoryRepository.Add(category);
                TempData["SuccessMessage"] = "Đã thêm danh mục thành công.";
                return RedirectToAction("Index", "Category", new { area = "Admin" });
            }
            return View(category);
        }

        // GET: /Admin/Category/Edit/{id}
        public IActionResult Edit(int id)
        {
            var category = _categoryRepository.GetById(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        // POST: /Admin/Category/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Category category)
        {
            if (ModelState.IsValid)
            {
                _categoryRepository.Update(category);
                TempData["SuccessMessage"] = "Đã cập nhật danh mục thành công.";
                return RedirectToAction("Index", "Category", new { area = "Admin" });
            }
            return View(category);
        }

        // GET: /Admin/Category/Delete/{id}
        public IActionResult Delete(int id)
        {
            var category = _categoryRepository.GetById(id);
            if (category == null)
            {
                return NotFound();
            }

            var hasProducts = _productRepository.GetAll().Any(p => p.CategoryId == id);
            ViewBag.HasProducts = hasProducts;

            return View(category);
        }

        // POST: /Admin/Category/Delete/{id}
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var hasProducts = _productRepository.GetAll().Any(p => p.CategoryId == id);
            if (hasProducts)
            {
                TempData["ErrorMessage"] = "Không thể xóa danh mục này vì đang có sản phẩm thuộc danh mục. Vui lòng xóa hoặc chuyển các sản phẩm trước.";
                return RedirectToAction("Index", "Category", new { area = "Admin" });
            }

            try
            {
                _categoryRepository.Delete(id);
                TempData["SuccessMessage"] = "Đã xóa danh mục thành công.";
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Đã xảy ra lỗi khi xóa danh mục.";
            }

            return RedirectToAction("Index", "Category", new { area = "Admin" });
        }
    }
}
