using CSI402.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SUSHI_Premium_Yakiniku.Controllers;

[Authorize(Roles = "Kitchen")]
public class KitchenController : Controller
{
    private readonly Csi402dbContext _db;

    public KitchenController(Csi402dbContext db)
    {
        _db = db;
    }

    [HttpGet("/Kitchen/KDS")]
    public IActionResult KDS()
    {
        ViewBag.Lines = _db.OrderFoods.ToList();
        List<ToKitchen> tickets = _db.ToKitchens.ToList();
        return View(tickets);
    }

    [HttpGet("/Kitchen/History")]
    public IActionResult History()
    {
        ViewBag.Lines = _db.OrderFoods.ToList();
        List<ToKitchen> tickets = _db.ToKitchens.ToList();
        return View(tickets);
    }

    [HttpPost("/Kitchen/KDS")]
    [ValidateAntiForgeryToken]
    public IActionResult KDS(int id)
    {
        List<ToKitchen> tickets = _db.ToKitchens.ToList();
        ToKitchen ticket = new ToKitchen();
        bool found = false;
        foreach (ToKitchen item in tickets)
        {
            if (item.Id == id)
            {
                ticket = item;
                found = true;
            }
        }
        if (found == false)
        {
            return RedirectToAction("KDS");
        }

        ticket.Status = "Served";
        ticket.StartCook = DateTime.Now;

        List<OrderFood> lines = _db.OrderFoods.ToList();
        foreach (OrderFood line in lines)
        {
            if (line.KitchenId == ticket.Id)
            {
                line.FoodStatus = "Served";
            }
        }

        _db.SaveChanges();
        return RedirectToAction("KDS");
    }

    [HttpPost("/Kitchen/Undo")]
    [ValidateAntiForgeryToken]
    public IActionResult Undo(int id)
    {
        List<ToKitchen> tickets = _db.ToKitchens.ToList();
        ToKitchen ticket = new ToKitchen();
        bool found = false;
        foreach (ToKitchen item in tickets)
        {
            if (item.Id == id)
            {
                ticket = item;
                found = true;
            }
        }
        if (found == false || ticket.Status != "Served")
        {
            return RedirectToAction("History");
        }

        ticket.Status = "Pending";
        ticket.StartCook = null;
        List<OrderFood> lines = _db.OrderFoods.ToList();
        foreach (OrderFood line in lines)
        {
            if (line.KitchenId == ticket.Id)
            {
                line.FoodStatus = "Pending";
            }
        }

        _db.SaveChanges();
        return RedirectToAction("History");
    }

    [HttpGet("/Kitchen/SoldOut")]
    public IActionResult SoldOut()
    {
        List<Food> foods = _db.Foods.ToList();
        return View(foods);
    }

    [HttpPost("/Kitchen/SoldOut")]
    [ValidateAntiForgeryToken]
    public IActionResult SoldOut(int id, string turn)
    {
        List<Food> foods = _db.Foods.ToList();
        foreach (Food food in foods)
        {
            if (food.Id == id && food.IsStop == false)
            {
                if (turn == "off")
                {
                    food.IsEmpty = false;
                }
                else
                {
                    food.IsEmpty = true;
                }
            }
        }

        _db.SaveChanges();
        return RedirectToAction("SoldOut");
    }
}
