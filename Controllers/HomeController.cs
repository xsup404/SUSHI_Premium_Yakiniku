using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using CSI402.Model;
using SUSHI_Premium_Yakiniku.Models;
using SUSHI_Premium_Yakiniku.ViewModels;

namespace SUSHI_Premium_Yakiniku.Controllers;

public class HomeController : Controller
{
    private readonly Csi402dbContext _db;

    public HomeController(Csi402dbContext db)
    {
        _db = db;
    }

    public IActionResult Lab9()
    {
        return View();
    }

    public IActionResult Lab9_1()
    {
        var StdList = (from s in _db.Labstudents
                       select s).ToList();
        return View(StdList);
    }

    [HttpPost]
    public IActionResult Lab9(Labstudent data)
    {
        if (data.StdPassword != null)
        {
            if (ModelState.IsValid)
            {
                var StdCheck = (from student in _db.Labstudents
                                where student.StdId == data.StdId
                                select student).FirstOrDefault();

                if (StdCheck == null)
                {
                    Labstudent s = new();
                    s.StdId = data.StdId;
                    s.StdPassword = data.StdPassword;
                    s.StdName = data.StdName;
                    s.StdLastname = data.StdLastname;

                    _db.Add(s);
                    _db.SaveChanges();
                    return View(data);
                }
                else
                {
                    ViewBag.Status = "Error!!!!";
                    return View(data);
                }
            }
        }
        else
        {
            ViewBag.Status = "Password Null!!!";
            return View(data);
        }

        return View(data);
    }

    public IActionResult Index()
    {
        ViewBag.Buffets = _db.Buffets.ToList();
        ViewBag.Foods = _db.Foods.ToList();
        ViewBag.Promos = _db.Promos.ToList();
        ViewBag.Perks = _db.BuffetTexts.ToList();
        return View();
    }

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });

    public IActionResult Lab5(string Name, string Lastname)
    {
        var Data = new Lab5ViewModel();
        Data.Name = string.IsNullOrEmpty(Name) ? "Supitcha" : Name;
        Data.Lastname = string.IsNullOrEmpty(Lastname) ? "Santhaweesuk" : Lastname;
        return View(Data);
    }

    public IActionResult Lab5_2()
    {
        var users = new List<Lab5ViewModel>()
        {
            new Lab5ViewModel { Name = "A", Lastname = "B" },
            new Lab5ViewModel { Name = "C", Lastname = "D" },
            new Lab5ViewModel { Name = "E", Lastname = "F" },
        };
        return View(users);
    }

    public IActionResult Lab5_3()
    {
        return View();

    }
    [HttpPost]
    public IActionResult Lab5_3(Lab5ViewModel Data)
    {
        return RedirectToAction("Lab5", "Home", new { Name = Data.Name, Lastname = Data.Lastname });
    }


}
