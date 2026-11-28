using System.Security.Claims;
using CSI402.Model;
using Microsoft.AspNetCore.Mvc;

namespace SUSHI_Premium_Yakiniku.Controllers;

public class CustomerController : Controller
{
    private readonly Csi402dbContext _db;

    public CustomerController(Csi402dbContext db)
    {
        _db = db;
    }

    [HttpGet("/Customer/Scan")]
    [HttpGet("/Customer/Scan/{code}")]
    public IActionResult Scan(string code)
    {
        if (code == null)
        {
            code = "";
        }

        OpenTable scanned = FindOpen(code);
        AttachMember(scanned);
        ViewBag.Code = code;
        ViewBag.Current = scanned;
        ViewBag.Buffets = _db.Buffets.ToList();
        return View("Scan", ActiveOpens());
    }

    [HttpGet("/Customer/Buffet")]
    public IActionResult Buffet(string code, string added)
    {
        if (code == null)
        {
            code = "";
        }
        if (added == null)
        {
            added = "";
        }
        return ShowBuffet(code, "", added);
    }

    [HttpGet("/Customer/Order")]
    public IActionResult Order(string code, string added)
    {
        if (added == null)
        {
            added = "";
        }
        return ShowOrder("", code, added);
    }

    [HttpPost("/Customer/Order")]
    [ValidateAntiForgeryToken]
    public IActionResult Order(string openId, int foodId, int quantity, string code)
    {
        if (code == null)
        {
            code = "";
        }
        if (quantity < 1)
        {
            return ShowOrder("กรอกจำนวนอย่างน้อย 1", code);
        }

        Guid id = Guid.Empty;
        bool idOk = Guid.TryParse(openId, out id);
        if (idOk == false)
        {
            return ShowOrder("เลือกโต๊ะที่เปิดอยู่", code);
        }

        List<OpenTable> opens = _db.OpenTables.ToList();
        OpenTable open = new OpenTable();
        bool foundOpen = false;
        foreach (OpenTable item in opens)
        {
            if (item.Id == id)
            {
                open = item;
                foundOpen = true;
            }
        }
        if (foundOpen == false)
        {
            return ShowOrder("ไม่พบโต๊ะนี้", code);
        }
        if (code != "" && open.QrCode != code)
        {
            return ShowOrder("คิวอาร์ไม่ตรงกับโต๊ะนี้", code);
        }
        bool stillOpen = false;
        List<OpenTable> active = ActiveOpens();
        foreach (OpenTable item in active)
        {
            if (item.Id == open.Id)
            {
                stillOpen = true;
            }
        }
        if (stillOpen == false)
        {
            return ShowOrder("โต๊ะนี้ปิดแล้ว", code);
        }

        List<Food> foods = _db.Foods.ToList();
        Food food = new Food();
        bool foundFood = false;
        foreach (Food item in foods)
        {
            if (item.Id == foodId && item.IsStop == false)
            {
                food = item;
                foundFood = true;
            }
        }
        if (foundFood == false)
        {
            return ShowOrder("ไม่พบอาหารนี้", code);
        }
        if (food.IsEmpty == true)
        {
            return ShowOrder("เมนูนี้หมดแล้ว", code);
        }
        if (open.SitType == "Buffet" && InBuffet(open, food) == false)
        {
            return ShowOrder("เมนูนี้ไม่อยู่ในแพ็กเกจบุฟเฟต์", code);
        }

        ToKitchen ticket = new ToKitchen();
        ticket.TableId = open.TableId;
        ticket.OpenId = open.Id;
        ticket.Status = "Pending";
        ticket.CreatedOn = DateTime.Now;
        _db.ToKitchens.Add(ticket);
        _db.SaveChanges();

        OrderFood line = new OrderFood();
        line.OpenId = open.Id;
        line.KitchenId = ticket.Id;
        line.FoodId = food.Id;
        line.NameTh = food.NameTh;
        line.Quantity = quantity;
        line.PriceEach = food.SinglePrice;
        line.IsFree = food.IsFree;
        if (open.SitType == "Buffet")
        {
            line.PriceEach = 0;
            line.IsFree = true;
        }
        line.Station = "ครัว";
        line.FoodStatus = "Pending";
        line.IsDrink = food.IsDrink;
        _db.OrderFoods.Add(line);
        _db.SaveChanges();

        if (code != "")
        {
            return RedirectToAction("Order", new { code = code });
        }
        return RedirectToAction("Order");
    }

    [HttpPost("/Customer/Order/Tap")]
    [ValidateAntiForgeryToken]
    public IActionResult Tap(int foodId, int step, string code)
    {
        if (code == null)
        {
            code = "";
        }
        OpenTable open = FindOpen(code);
        string back = "/Customer/Order?code=" + code + "#food-" + foodId;
        if (open.SitType == "Buffet")
        {
            back = "/Customer/Buffet?code=" + code + "#food-" + foodId;
        }
        if (step != 1 && step != -1)
        {
            return Redirect(back);
        }
        if (open.Id == Guid.Empty)
        {
            return ShowOrder("เปิดเมนูจากคิวอาร์ของโต๊ะ", code);
        }

        List<Food> foods = _db.Foods.ToList();
        Food food = new Food();
        bool foundFood = false;
        foreach (Food item in foods)
        {
            if (item.Id == foodId && item.IsStop == false)
            {
                food = item;
                foundFood = true;
            }
        }
        if (foundFood == false)
        {
            return ShowOrder("ไม่พบอาหารนี้", code);
        }
        if (food.IsEmpty == true && step == 1)
        {
            return ShowOrder("เมนูนี้หมดแล้ว", code);
        }
        if (open.SitType == "Buffet" && InBuffet(open, food) == false)
        {
            return ShowOrder("เมนูนี้ไม่อยู่ในแพ็กเกจบุฟเฟต์", code);
        }

        List<CartLine> picks = ReadCart(code);
        CartLine current = new CartLine();
        bool found = false;
        foreach (CartLine pick in picks)
        {
            if (pick.FoodId == food.Id)
            {
                current = pick;
                found = true;
            }
        }

        if (step == 1)
        {
            if (found == false)
            {
                CartLine addedLine = new CartLine();
                addedLine.FoodId = food.Id;
                addedLine.NameTh = food.NameTh;
                addedLine.Quantity = 1;
                picks.Add(addedLine);
            }
            else if (current.Quantity < 20)
            {
                current.Quantity = current.Quantity + 1;
            }
        }
        else if (found == true)
        {
            current.Quantity = current.Quantity - 1;
            if (current.Quantity < 1)
            {
                List<CartLine> left = new List<CartLine>();
                foreach (CartLine pick in picks)
                {
                    if (pick.FoodId != food.Id)
                    {
                        left.Add(pick);
                    }
                }
                picks = left;
            }
        }

        WriteCart(code, picks);
        return Redirect(back);
    }

    [HttpGet("/Customer/History")]
    public IActionResult History(string code)
    {
        if (code == null)
        {
            code = "";
        }

        OpenTable current = FindOpen(code);
        List<OrderFood> orders = new List<OrderFood>();
        List<OrderFood> allOrders = _db.OrderFoods.ToList();
        foreach (OrderFood line in allOrders)
        {
            if (current.Id != Guid.Empty && line.OpenId == current.Id)
            {
                orders.Add(line);
            }
        }

        ViewBag.Code = code;
        ViewBag.Current = current;
        return View("History", orders);
    }

    [HttpGet("/Customer/Confirm")]
    public IActionResult Confirm(string code)
    {
        if (code == null)
        {
            code = "";
        }

        OpenTable current = FindOpen(code);
        List<Food> foods = _db.Foods.ToList();
        List<CartLine> picks = ReadCart(code);
        foreach (CartLine pick in picks)
        {
            foreach (Food food in foods)
            {
                if (food.Id == pick.FoodId)
                {
                    pick.NameTh = food.NameTh;
                }
            }
        }

        ViewBag.Code = code;
        ViewBag.Current = current;
        ViewBag.Picks = picks;
        return View("Confirm", foods);
    }

    [HttpPost("/Customer/AskBill")]
    [ValidateAntiForgeryToken]
    public IActionResult AskBill(string code)
    {
        if (code == null)
        {
            code = "";
        }
        OpenTable open = FindOpen(code);
        if (open.Id == Guid.Empty)
        {
            return Redirect("/Customer/Scan");
        }

        open.AskBill = true;
        _db.SaveChanges();
        return BackToTable(open, "ส่งคำขอเช็คบิลแล้ว");
    }

    [HttpPost("/Customer/RunDiscount")]
    [ValidateAntiForgeryToken]
    public IActionResult RunDiscount(string code)
    {
        if (code == null)
        {
            code = "";
        }
        OpenTable open = FindOpen(code);
        if (open.Id == Guid.Empty)
        {
            return Redirect("/Customer/Scan");
        }
        if (open.MemberCode == null || open.MemberCode == "")
        {
            return BackToTable(open, "ยังไม่ได้ผูกสมาชิก");
        }

        open.Run5kmDiscount = true;
        _db.SaveChanges();
        return BackToTable(open, "ใช้ส่วนลดวิ่งแล้ว");
    }

    [HttpPost("/Customer/Order/Add")]
    [ValidateAntiForgeryToken]
    public IActionResult Add(string code)
    {
        if (code == null)
        {
            code = "";
        }

        OpenTable open = FindOpen(code);
        if (open.Id == Guid.Empty)
        {
            return ShowOrder("เปิดเมนูจากคิวอาร์ของโต๊ะ", code);
        }

        List<CartLine> picks = ReadCart(code);
        if (picks.Count == 0)
        {
            return Redirect("/Customer/Order?code=" + code);
        }

        List<Food> foods = _db.Foods.ToList();
        foreach (CartLine pick in picks)
        {
            Food food = new Food();
            bool foundFood = false;
            foreach (Food item in foods)
            {
                if (item.Id == pick.FoodId && item.IsStop == false)
                {
                    food = item;
                    foundFood = true;
                }
            }
            bool inMenu = false;
            if (foundFood == true && pick.Quantity > 0)
            {
                inMenu = true;
            }
            if (foundFood == true && food.IsEmpty == true)
            {
                inMenu = false;
            }
            if (open.SitType == "Buffet" && InBuffet(open, food) == false)
            {
                inMenu = false;
            }
            if (inMenu == true)
            {
                int qty = pick.Quantity;
                if (qty > 20)
                {
                    qty = 20;
                }

                ToKitchen ticket = new ToKitchen();
                ticket.TableId = open.TableId;
                ticket.OpenId = open.Id;
                ticket.Status = "Pending";
                ticket.CreatedOn = DateTime.Now;
                _db.ToKitchens.Add(ticket);
                _db.SaveChanges();

                OrderFood line = new OrderFood();
                line.OpenId = open.Id;
                line.KitchenId = ticket.Id;
                line.FoodId = food.Id;
                line.NameTh = food.NameTh;
                line.Quantity = qty;
                line.PriceEach = food.SinglePrice;
                line.IsFree = food.IsFree;
                if (open.SitType == "Buffet")
                {
                    line.PriceEach = 0;
                    line.IsFree = true;
                }
                line.Station = "ครัว";
                line.FoodStatus = "Pending";
                line.IsDrink = food.IsDrink;
                _db.OrderFoods.Add(line);
                _db.SaveChanges();
            }
        }

        WriteCart(code, new List<CartLine>());
        if (open.SitType == "Buffet")
        {
            return Redirect("/Customer/Buffet?code=" + code + "&added=1");
        }
        return Redirect("/Customer/Order?code=" + code + "&added=1");
    }

    [HttpPost("/Customer/Order/Qty")]
    [ValidateAntiForgeryToken]
    public IActionResult ChangeQty(int lineId, int quantity, string code)
    {
        if (code == null)
        {
            code = "";
        }

        OpenTable open = FindOpen(code);
        if (open.Id == Guid.Empty)
        {
            return ShowOrder("เปิดเมนูจากคิวอาร์ของโต๊ะ", code);
        }

        List<OrderFood> lines = _db.OrderFoods.ToList();
        OrderFood line = new OrderFood();
        bool found = false;
        foreach (OrderFood item in lines)
        {
            if (item.LineId == lineId && item.OpenId == open.Id)
            {
                line = item;
                found = true;
            }
        }
        if (found == false)
        {
            return ShowOrder("ไม่พบรายการนี้", code);
        }
        if (line.FoodStatus != "Pending")
        {
            return ShowOrder("ครัวรับรายการนี้แล้ว แก้จำนวนไม่ได้", code);
        }

        if (quantity < 1)
        {
            int kitchenId = 0;
            if (line.KitchenId != null)
            {
                kitchenId = line.KitchenId.Value;
            }
            _db.OrderFoods.Remove(line);
            _db.SaveChanges();

            if (kitchenId != 0)
            {
                bool used = false;
                List<OrderFood> left = _db.OrderFoods.ToList();
                foreach (OrderFood item in left)
                {
                    if (item.KitchenId == kitchenId)
                    {
                        used = true;
                    }
                }
                if (used == false)
                {
                    List<ToKitchen> tickets = _db.ToKitchens.ToList();
                    foreach (ToKitchen ticket in tickets)
                    {
                        if (ticket.Id == kitchenId)
                        {
                            _db.ToKitchens.Remove(ticket);
                        }
                    }
                    _db.SaveChanges();
                }
            }
        }
        else
        {
            if (quantity > 20)
            {
                quantity = 20;
            }
            line.Quantity = quantity;
            _db.SaveChanges();
        }

        return RedirectToAction("Order", new { code = code });
    }

    private IActionResult ShowOrder(string error, string code, string added = "")
    {
        if (code == null)
        {
            code = "";
        }
        if (added == null)
        {
            added = "";
        }

        OpenTable current = FindOpen(code);
        AttachMember(current);
        if (current.Id != Guid.Empty && current.SitType == "Buffet")
        {
            return ShowBuffet(code, error, added);
        }

        List<OrderFood> orders = new List<OrderFood>();
        List<OrderFood> allOrders = _db.OrderFoods.ToList();
        foreach (OrderFood line in allOrders)
        {
            if (current.Id != Guid.Empty && line.OpenId == current.Id)
            {
                orders.Add(line);
            }
            if (current.Id == Guid.Empty && code == "")
            {
                orders.Add(line);
            }
        }

        ViewBag.Error = error;
        ViewBag.Code = code;
        ViewBag.Current = current;
        PutNotice();
        ViewBag.Opens = ActiveOpens();
        ViewBag.Orders = orders;
        if (added == "1")
        {
            ViewBag.Added = "ยืนยันรายการแล้ว";
        }
        else
        {
            ViewBag.Added = "";
        }

        List<Food> foods = _db.Foods.ToList();
        List<CartLine> picks = ReadCart(code);
        foreach (CartLine pick in picks)
        {
            foreach (Food food in foods)
            {
                if (food.Id == pick.FoodId)
                {
                    pick.NameTh = food.NameTh;
                }
            }
        }
        ViewBag.Picks = picks;
        return View("Order", foods);
    }

    private List<CartLine> ReadCart(string code)
    {
        List<CartLine> picks = new List<CartLine>();
        string raw = HttpContext.Session.GetString("cart-" + code);
        if (raw == null || raw == "")
        {
            return picks;
        }

        string[] parts = raw.Split(',');
        foreach (string part in parts)
        {
            string[] pair = part.Split(':');
            if (pair.Length == 2)
            {
                int foodId = 0;
                int qty = 0;
                bool okId = int.TryParse(pair[0], out foodId);
                bool okQty = int.TryParse(pair[1], out qty);
                if (okId == true && okQty == true && qty > 0)
                {
                    CartLine line = new CartLine();
                    line.FoodId = foodId;
                    line.Quantity = qty;
                    picks.Add(line);
                }
            }
        }
        return picks;
    }

    private void WriteCart(string code, List<CartLine> picks)
    {
        string raw = "";
        foreach (CartLine pick in picks)
        {
            if (pick.Quantity > 0)
            {
                if (raw != "")
                {
                    raw = raw + ",";
                }
                raw = raw + pick.FoodId + ":" + pick.Quantity;
            }
        }
        HttpContext.Session.SetString("cart-" + code, raw);
    }

    private List<OpenTable> ActiveOpens()
    {
        List<OpenTable> list = new List<OpenTable>();
        List<ShopTable> tables = _db.ShopTables.ToList();
        List<OpenTable> opens = _db.OpenTables.ToList();
        foreach (ShopTable table in tables)
        {
            if (table.OpenId != null)
            {
                foreach (OpenTable open in opens)
                {
                    if (open.Id == table.OpenId)
                    {
                        list.Add(open);
                    }
                }
            }
        }
        return list;
    }

    private OpenTable FindOpen(string code)
    {
        OpenTable found = new OpenTable();
        found.Id = Guid.Empty;
        if (code == null || code == "")
        {
            return found;
        }

        List<OpenTable> opens = ActiveOpens();
        foreach (OpenTable open in opens)
        {
            if (open.QrCode == code)
            {
                found = open;
            }
        }
        return found;
    }

    private IActionResult ShowBuffet(string code, string error, string added)
    {
        OpenTable current = FindOpen(code);
        AttachMember(current);
        Buffet tier = new Buffet();
        bool foundTier = false;
        List<Food> menu = new List<Food>();
        if (current.Id != Guid.Empty && current.SitType == "Buffet" && current.BuffetPrice != null)
        {
            int price = current.BuffetPrice.Value;
            List<Buffet> buffets = _db.Buffets.ToList();
            foreach (Buffet item in buffets)
            {
                if (item.Price == price)
                {
                    tier = item;
                    foundTier = true;
                }
            }

            List<Food> foods = _db.Foods.ToList();
            foreach (Food food in foods)
            {
                if (food.IsStop == false && InBuffet(current, food) == true)
                {
                    menu.Add(food);
                }
            }
        }

        ViewBag.Code = code;
        ViewBag.Current = current;
        PutNotice();
        ViewBag.Tier = tier;
        ViewBag.FoundTier = foundTier;
        ViewBag.Foods = menu;
        ViewBag.Picks = ReadCart(code);
        ViewBag.Error = error;
        if (added == "1")
        {
            ViewBag.Added = "ยืนยันรายการแล้ว";
        }
        else
        {
            ViewBag.Added = "";
        }
        return View("Buffet", menu);
    }

    private IActionResult BackToTable(OpenTable open, string notice)
    {
        TempData["Notice"] = notice;
        if (open.SitType == "Buffet")
        {
            return Redirect("/Customer/Buffet?code=" + open.QrCode);
        }
        return Redirect("/Customer/Order?code=" + open.QrCode);
    }

    private void PutNotice()
    {
        string notice = "";
        if (TempData["Notice"] != null)
        {
            notice = TempData["Notice"].ToString();
        }
        ViewBag.Notice = notice;
    }

    private void AttachMember(OpenTable open)
    {
        ViewBag.MemberName = "";
        if (open.Id == Guid.Empty)
        {
            return;
        }

        string code = "";
        if (open.MemberCode != null)
        {
            code = open.MemberCode;
        }

        Claim claim = User.FindFirst("member_code");
        if (claim != null && claim.Value != "" && code == "")
        {
            code = claim.Value;
        }

        if (code == "")
        {
            return;
        }

        List<Member> members = _db.Members.ToList();
        Member member = new Member();
        bool found = false;
        foreach (Member item in members)
        {
            if (item.Code == code)
            {
                member = item;
                found = true;
            }
        }
        if (found == false)
        {
            return;
        }

        ViewBag.MemberName = member.NameTh;
        bool changed = false;
        if (open.MemberCode == null || open.MemberCode == "")
        {
            open.MemberCode = member.Code;
            changed = true;
        }
        if (open.MemberCode == member.Code && member.BirthMonth == DateTime.Now.Month && open.BirthdayDiscount == false)
        {
            open.BirthdayDiscount = true;
            changed = true;
        }
        if (changed == true)
        {
            _db.SaveChanges();
        }
    }

    private bool InBuffet(OpenTable open, Food food)
    {
        if (open.SitType != "Buffet")
        {
            return false;
        }
        if (open.BuffetPrice == null)
        {
            return false;
        }
        if (food.BuffetFrom == null)
        {
            return false;
        }
        if (food.BuffetFrom <= open.BuffetPrice)
        {
            return true;
        }
        return false;
    }
}
