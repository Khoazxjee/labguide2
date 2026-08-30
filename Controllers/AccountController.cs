using Microsoft.AspNetCore.Mvc;
using MyAppMVC.Models;

namespace MyAppMVC.Controllers;

public class AccountController : Controller
{
    private static readonly List<Account> Accounts =
    [
        new()
        {
            Id = 1,
            Name = "Hoàng Anh",
            Email = "anh@gmail.com",
            Phone = "0986456789",
            Address = "Hà Nội",
            Avatar = "/images/avatar/01.png",
            Gender = 1,
            Bio = "Sinh viên thiết kế web yêu thích ASP.NET Core MVC.",
            Birthday = new DateTime(1998, 7, 15)
        },
        new()
        {
            Id = 2,
            Name = "Trường Giang",
            Email = "giang@gmail.com",
            Phone = "0986123456",
            Address = "Đà Nẵng",
            Avatar = "/images/avatar/02.png",
            Gender = 1,
            Bio = "Quan tâm đến UI, routing và cách truyền dữ liệu qua ViewBag.",
            Birthday = new DateTime(1999, 3, 20)
        },
        new()
        {
            Id = 3,
            Name = "Hoàng Thúy",
            Email = "thuy@gmail.com",
            Phone = "0977123456",
            Address = "TP. Ho Chi Minh",
            Avatar = "/images/avatar/03.png",
            Gender = 0,
            Bio = "Thích xây dựng các trang web có bố cục rõ ràng và dễ sử dụng.",
            Birthday = new DateTime(2000, 11, 2)
        }
    ];

    public IActionResult Index()
    {
        ViewBag.Accounts = Accounts;
        return View();
    }

    public IActionResult Profile(int id = 1)
    {
        Account? account = Accounts.FirstOrDefault(item => item.Id == id);

        if (account is null)
        {
            return NotFound();
        }

        ViewBag.Account = account;
        return View();
    }
}
