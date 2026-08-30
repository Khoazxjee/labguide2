using Microsoft.AspNetCore.Mvc;
using MyAppMVC.Models;

namespace MyAppMVC.Controllers;

public class ProductController : Controller
{
    private static readonly List<Category> Categories =
    [
        new() { Id = 1, Name = "Laptop" },
        new() { Id = 2, Name = "Phụ kiện" },
        new() { Id = 3, Name = "Thiết bị nghe nhìn" },
        new() { Id = 4, Name = "Thời trang công nghệ" }
    ];

    private static readonly List<Product> Products =
    [
        new()
        {
            Id = 1,
            Name = "Laptop DevMaster Pro 14",
            Image = "/images/products/laptop.png",
            Price = 22990000,
            SalePrice = 19990000,
            CategoryId = 1,
            Description = "Laptop mỏng nhẹ, màn hình 14 inch, phù hợp học lập trình và thiết kế web.",
            Status = true,
            CreatedAt = new DateTime(2026, 8, 1)
        },
        new()
        {
            Id = 2,
            Name = "Laptop Creator Studio 16",
            Image = "/images/products/laptop-creator.png",
            Price = 32990000,
            SalePrice = 29990000,
            CategoryId = 1,
            Description = "Cấu hình mạnh cho đồ họa, render video và các project web front-end lớn.",
            Status = true,
            CreatedAt = new DateTime(2026, 8, 3)
        },
        new()
        {
            Id = 3,
            Name = "Bàn phím cơ Mini",
            Image = "/images/products/keyboard.png",
            Price = 1590000,
            SalePrice = 1290000,
            CategoryId = 2,
            Description = "Bàn phím cơ layout gọn, gõ êm tay, có đèn nền và kết nối USB-C.",
            Status = true,
            CreatedAt = new DateTime(2026, 8, 5)
        },
        new()
        {
            Id = 4,
            Name = "Chuột Wireless Precision",
            Image = "/images/products/mouse.png",
            Price = 890000,
            SalePrice = 690000,
            CategoryId = 2,
            Description = "Chuột không dây nhẹ, cảm biến chính xác, phù hợp làm việc và học tập.",
            Status = true,
            CreatedAt = new DateTime(2026, 8, 8)
        },
        new()
        {
            Id = 5,
            Name = "Tai nghe Studio Bass",
            Image = "/images/products/headphones.png",
            Price = 2490000,
            SalePrice = 1990000,
            CategoryId = 3,
            Description = "Tai nghe chụp tai có âm bass dày, micro đàm thoại rõ và đệm tai êm.",
            Status = true,
            CreatedAt = new DateTime(2026, 8, 10)
        },
        new()
        {
            Id = 6,
            Name = "Webcam Full HD",
            Image = "/images/products/webcam.png",
            Price = 1290000,
            SalePrice = 990000,
            CategoryId = 3,
            Description = "Webcam 1080p hỗ trợ học trực tuyến, họp nhóm và thuyết trình sản phẩm.",
            Status = false,
            CreatedAt = new DateTime(2026, 8, 11)
        },
        new()
        {
            Id = 7,
            Name = "Đồng hồ Smart Fit",
            Image = "/images/products/watch.png",
            Price = 3490000,
            SalePrice = 2890000,
            CategoryId = 4,
            Description = "Đồng hồ thông minh theo dõi sức khỏe, lịch học và thông báo từ điện thoại.",
            Status = true,
            CreatedAt = new DateTime(2026, 8, 14)
        },
        new()
        {
            Id = 8,
            Name = "Ba lô Laptop Urban",
            Image = "/images/products/backpack.png",
            Price = 1190000,
            SalePrice = 890000,
            CategoryId = 4,
            Description = "Ba lô chống sốc laptop, nhiều ngăn và chất liệu chống nước nhẹ.",
            Status = true,
            CreatedAt = new DateTime(2026, 8, 16)
        }
    ];

    public IActionResult Index(int? categoryId)
    {
        List<Product> products = categoryId.HasValue
            ? Products.Where(item => item.CategoryId == categoryId.Value).ToList()
            : Products;

        ViewBag.Categories = Categories;
        ViewBag.Products = products;
        ViewBag.SelectedCategoryId = categoryId;
        ViewBag.SelectedCategoryName = Categories.FirstOrDefault(item => item.Id == categoryId)?.Name;

        return View();
    }

    public IActionResult Detail(int id)
    {
        Product? product = Products.FirstOrDefault(item => item.Id == id);

        if (product is null)
        {
            return NotFound();
        }

        ViewBag.Product = product;
        ViewBag.Category = Categories.FirstOrDefault(item => item.Id == product.CategoryId);

        return View();
    }
}
