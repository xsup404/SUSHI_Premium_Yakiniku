using CSI402.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SUSHI_Premium_Yakiniku.Controllers;

[Authorize(Roles = "Manager")]
public class ManagerController : Controller
{
    private readonly Csi402dbContext _db;

    public ManagerController(Csi402dbContext db)
    {
        _db = db;
    }

    [HttpGet("/Manager/Dashboard")]
    public IActionResult Dashboard()
    {
        ViewBag.Here = "dash";
        List<Bill> bills = Load();
        return View("Dashboard", bills);
    }


    [HttpPost("/Manager/MoreTime")]
    [ValidateAntiForgeryToken]
    public IActionResult MoreTime(string openId, string back)
    {
        Guid id = Guid.Empty;
        bool idOk = Guid.TryParse(openId, out id);
        if (idOk == false)
        {
            TempData["Error"] = "ไม่พบโต๊ะนี้";
            return RedirectToAction("Dashboard");
        }

        List<OpenTable> opens = _db.OpenTables.ToList();
        OpenTable open = new OpenTable();
        bool found = false;
        foreach (OpenTable item in opens)
        {
            if (item.Id == id)
            {
                open = item;
                found = true;
            }
        }
        if (found == false)
        {
            TempData["Error"] = "ไม่พบโต๊ะนี้";
            return RedirectToAction("Dashboard");
        }
        if (open.SitType != "Buffet")
        {
            TempData["Error"] = "อาลาคาร์ตไม่จำกัดเวลา";
            return RedirectToAction("Dashboard");
        }

        List<Bill> bills = _db.Bills.ToList();
        foreach (Bill bill in bills)
        {
            if (bill.OpenId == open.Id)
            {
                TempData["Error"] = "โต๊ะนี้ปิดบิลแล้ว";
                return RedirectToAction("Dashboard");
            }
        }

        List<ShopTable> tables = _db.ShopTables.ToList();
        bool stillOpen = false;
        foreach (ShopTable table in tables)
        {
            if (table.OpenId == open.Id)
            {
                stillOpen = true;
            }
        }
        if (stillOpen == false)
        {
            TempData["Error"] = "โต๊ะนี้ปิดแล้ว";
            return RedirectToAction("Dashboard");
        }

        open.MoreMinutes = open.MoreMinutes + 30;
        _db.SaveChanges();
        TempData["Done"] = "ต่อเวลาโต๊ะ " + open.TableId + " อีก 30 นาที";
        return Go(back);
    }

    [HttpPost("/Manager/CancelBill")]
    [ValidateAntiForgeryToken]
    public IActionResult CancelBill(string openId, string why, string back)
    {
        if (why == null)
        {
            why = "";
        }
        why = why.Trim();
        if (why == "")
        {
            TempData["Error"] = "กรอกเหตุผลที่ยกเลิก";
            return Go(back);
        }
        if (why.Length > 200)
        {
            TempData["Error"] = "เหตุผลยาวเกิน";
            return Go(back);
        }

        Guid id = Guid.Empty;
        bool idOk = Guid.TryParse(openId, out id);
        if (idOk == false)
        {
            TempData["Error"] = "ไม่พบบิลนี้";
            return Go(back);
        }

        List<Bill> bills = _db.Bills.ToList();
        Bill bill = new Bill();
        bool found = false;
        foreach (Bill item in bills)
        {
            if (item.OpenId == id)
            {
                bill = item;
                found = true;
            }
        }
        if (found == false)
        {
            TempData["Error"] = "ไม่พบบิลนี้";
            return Go(back);
        }
        if (bill.ClosedOn.Date != DateTime.Today)
        {
            TempData["Error"] = "ยกเลิกได้เฉพาะบิลวันนี้";
            return Go(back);
        }
        if (bill.IsCancel == true)
        {
            TempData["Error"] = "บิลนี้ยกเลิกแล้ว";
            return Go(back);
        }

        bill.IsCancel = true;
        bill.CancelWhy = why;
        string who = "";
        if (User.Identity != null && User.Identity.Name != null)
        {
            who = User.Identity.Name;
        }
        bill.CancelBy = who;
        bill.CancelOn = DateTime.Now;
        _db.SaveChanges();
        TempData["Done"] = "ยกเลิกบิลโต๊ะ " + bill.TableId + " แล้ว";
        return Go(back);
    }

    private IActionResult Go(string back)
    {
        if (back == "bills")
        {
            return Redirect("/Manager/Bills");
        }
        if (back == "tables")
        {
            return Redirect("/Manager/Tables");
        }
        if (back != null && back.StartsWith("bill:") == true)
        {
            return Redirect("/Manager/Bill?openId=" + back.Substring(5));
        }
        return RedirectToAction("Dashboard");
    }

    private List<Bill> Load()
    {
        List<ShopTable> tables = _db.ShopTables.ToList();
        for (int i = 0; i < tables.Count; i++)
        {
            for (int j = i + 1; j < tables.Count; j++)
            {
                if (tables[j].Id < tables[i].Id)
                {
                    ShopTable temp = tables[i];
                    tables[i] = tables[j];
                    tables[j] = temp;
                }
            }
        }

        List<OpenTable> opens = _db.OpenTables.ToList();
        List<ToKitchen> tickets = _db.ToKitchens.ToList();
        List<OrderFood> orders = _db.OrderFoods.ToList();
        List<Pay> pays = _db.Pays.ToList();
        List<Food> foods = _db.Foods.ToList();
        List<Buffet> buffets = _db.Buffets.ToList();
        List<Bill> bills = _db.Bills.ToList();
        for (int i = 0; i < bills.Count; i++)
        {
            for (int j = i + 1; j < bills.Count; j++)
            {
                if (bills[j].ClosedOn > bills[i].ClosedOn)
                {
                    Bill temp = bills[i];
                    bills[i] = bills[j];
                    bills[j] = temp;
                }
            }
        }

        int openCount = 0;
        int buffetOpen = 0;
        int alaOpen = 0;
        int guestCount = 0;
        foreach (ShopTable table in tables)
        {
            if (table.OpenId != null)
            {
                openCount = openCount + 1;
                foreach (OpenTable open in opens)
                {
                    if (open.Id == table.OpenId)
                    {
                        guestCount = guestCount + open.Adults + open.Children;
                        if (open.SitType == "Buffet")
                        {
                            buffetOpen = buffetOpen + 1;
                        }
                        else
                        {
                            alaOpen = alaOpen + 1;
                        }
                    }
                }
            }
        }

        int waitCook = 0;
        int cooking = 0;
        int ready = 0;
        foreach (ToKitchen ticket in tickets)
        {
            if (ticket.Status == "Pending")
            {
                waitCook = waitCook + 1;
            }
            else if (ticket.Status == "Cooking")
            {
                cooking = cooking + 1;
            }
            else if (ticket.Status == "Ready")
            {
                ready = ready + 1;
            }
        }

        int billToday = 0;
        int cancelToday = 0;
        decimal saleToday = 0;
        decimal buffetSale = 0;
        decimal alaSale = 0;
        decimal cashToday = 0;
        decimal promptToday = 0;
        decimal cardToday = 0;
        decimal transferToday = 0;
        List<Bill> today = new List<Bill>();
        foreach (Bill bill in bills)
        {
            if (bill.ClosedOn.Date == DateTime.Today)
            {
                if (bill.IsCancel == true)
                {
                    cancelToday = cancelToday + 1;
                }
                else
                {
                    billToday = billToday + 1;
                    saleToday = saleToday + bill.Total;
                    today.Add(bill);
                    if (bill.BillType == "Buffet")
                    {
                        buffetSale = buffetSale + bill.Total;
                    }
                    else
                    {
                        alaSale = alaSale + bill.Total;
                    }
                    foreach (Pay pay in pays)
                    {
                        if (pay.OpenId == bill.OpenId)
                        {
                            if (pay.Method == "Cash")
                            {
                                cashToday = cashToday + pay.Amount;
                            }
                            else if (pay.Method == "PromptPay")
                            {
                                promptToday = promptToday + pay.Amount;
                            }
                            else if (pay.Method == "CreditCard")
                            {
                                cardToday = cardToday + pay.Amount;
                            }
                            else if (pay.Method == "Transfer")
                            {
                                transferToday = transferToday + pay.Amount;
                            }
                        }
                    }
                }
            }
        }

        int emptyFood = 0;
        foreach (Food food in foods)
        {
            if (food.IsStop == false && food.IsEmpty == true)
            {
                emptyFood = emptyFood + 1;
            }
        }

        List<DishCount> dishes = new List<DishCount>();
        foreach (OrderFood line in orders)
        {
            if (line.KitchenId != null)
            {
                ToKitchen ticket = new ToKitchen();
                bool foundTicket = false;
                foreach (ToKitchen item in tickets)
                {
                    if (item.Id == line.KitchenId)
                    {
                        ticket = item;
                        foundTicket = true;
                    }
                }
                if (foundTicket == true && ticket.CreatedOn.Date == DateTime.Today)
                {
                    bool named = false;
                    foreach (DishCount dish in dishes)
                    {
                        if (dish.NameTh == line.NameTh)
                        {
                            dish.Qty = dish.Qty + line.Quantity;
                            named = true;
                        }
                    }
                    if (named == false)
                    {
                        DishCount dish = new DishCount();
                        dish.NameTh = line.NameTh;
                        dish.Qty = line.Quantity;
                        dishes.Add(dish);
                    }
                }
            }
        }
        for (int i = 0; i < dishes.Count; i++)
        {
            for (int j = i + 1; j < dishes.Count; j++)
            {
                if (dishes[j].Qty > dishes[i].Qty)
                {
                    DishCount tempDish = dishes[i];
                    dishes[i] = dishes[j];
                    dishes[j] = tempDish;
                }
            }
        }
        List<DishCount> top = new List<DishCount>();
        int rank = 0;
        foreach (DishCount dish in dishes)
        {
            if (rank < 5)
            {
                top.Add(dish);
                rank = rank + 1;
            }
        }

        ViewBag.Tables = tables;
        ViewBag.Opens = opens;
        ViewBag.Pays = pays;
        ViewBag.Buffets = buffets;
        ViewBag.Today = today;
        ViewBag.TableCount = tables.Count;
        ViewBag.OpenCount = openCount;
        ViewBag.BuffetOpen = buffetOpen;
        ViewBag.AlaOpen = alaOpen;
        ViewBag.GuestCount = guestCount;
        ViewBag.WaitCook = waitCook;
        ViewBag.Cooking = cooking;
        ViewBag.Ready = ready;
        ViewBag.BillToday = billToday;
        ViewBag.CancelToday = cancelToday;
        ViewBag.SaleToday = saleToday;
        ViewBag.BuffetSale = buffetSale;
        ViewBag.AlaSale = alaSale;
        ViewBag.CashToday = cashToday;
        ViewBag.PromptToday = promptToday;
        ViewBag.CardToday = cardToday;
        ViewBag.TransferToday = transferToday;
        ViewBag.EmptyFood = emptyFood;
        ViewBag.Top = top;
        return bills;
    }

    [HttpGet("/Manager/Bills")]
    public IActionResult Bills(string from, string to)
    {
        ViewBag.Here = "bills";
        DateTime[] range = Range(from, to, false);
        List<Bill> chosen = BillsIn(range[0], range[1]);
        FillMoney(chosen, range[0], range[1]);
        return View(chosen);
    }

    [HttpGet("/Manager/Bill")]
    public IActionResult Bill(string openId)
    {
        ViewBag.Here = "bills";
        Guid id = Guid.Empty;
        bool idOk = Guid.TryParse(openId, out id);
        if (idOk == false)
        {
            return Redirect("/Manager/Bills");
        }
        List<Bill> bills = _db.Bills.ToList();
        Bill bill = new Bill();
        bool found = false;
        foreach (Bill item in bills)
        {
            if (item.OpenId == id)
            {
                bill = item;
                found = true;
            }
        }
        if (found == false)
        {
            return Redirect("/Manager/Bills");
        }
        List<Pay> pays = new List<Pay>();
        foreach (Pay pay in _db.Pays.ToList())
        {
            if (pay.OpenId == bill.OpenId)
            {
                pays.Add(pay);
            }
        }
        List<OrderFood> lines = new List<OrderFood>();
        foreach (OrderFood line in _db.OrderFoods.ToList())
        {
            if (line.OpenId == bill.OpenId && line.FoodStatus != "Cancelled")
            {
                lines.Add(line);
            }
        }
        ViewBag.Pays = pays;
        ViewBag.Lines = lines;
        ViewBag.PayText = PayText(bill, _db.Pays.ToList());
        return View(bill);
    }

    [HttpGet("/Manager/Tables")]
    public IActionResult Tables()
    {
        ViewBag.Here = "tables";
        List<ShopTable> tables = _db.ShopTables.ToList();
        for (int i = 0; i < tables.Count; i++)
        {
            for (int j = i + 1; j < tables.Count; j++)
            {
                if (tables[j].Id < tables[i].Id)
                {
                    ShopTable temp = tables[i];
                    tables[i] = tables[j];
                    tables[j] = temp;
                }
            }
        }
        ViewBag.Opens = _db.OpenTables.ToList();
        ViewBag.Buffets = _db.Buffets.ToList();
        ViewBag.Calls = _db.CallStaffs.ToList();
        return View(tables);
    }

    [HttpPost("/Manager/ClearTable")]
    [ValidateAntiForgeryToken]
    public IActionResult ClearTable(int tableId)
    {
        List<ShopTable> tables = _db.ShopTables.ToList();
        foreach (ShopTable table in tables)
        {
            if (table.Id == tableId && table.OpenId != null)
            {
                foreach (OpenTable open in _db.OpenTables.ToList())
                {
                    if (open.Id == table.OpenId)
                    {
                        open.AskBill = false;
                    }
                }
            }
        }
        foreach (CallStaff call in _db.CallStaffs.ToList())
        {
            if (call.TableId == tableId && call.Done == false)
            {
                call.Done = true;
            }
        }
        _db.SaveChanges();
        TempData["Done"] = "รับเรื่องโต๊ะ " + tableId + " แล้ว";
        return Redirect("/Manager/Tables");
    }

    [HttpGet("/Manager/Staff")]
    public IActionResult Staff()
    {
        ViewBag.Here = "staff";
        List<Staff> people = _db.Staff.ToList();
        for (int i = 0; i < people.Count; i++)
        {
            for (int j = i + 1; j < people.Count; j++)
            {
                if (string.Compare(people[j].NameTh, people[i].NameTh) < 0)
                {
                    Staff temp = people[i];
                    people[i] = people[j];
                    people[j] = temp;
                }
            }
        }
        return View(people);
    }

    [HttpGet("/Manager/Staff/One")]
    public IActionResult StaffOne(int id)
    {
        ViewBag.Here = "staff";
        Staff person = new Staff();
        bool found = false;
        foreach (Staff item in _db.Staff.ToList())
        {
            if (item.Id == id)
            {
                person = item;
                found = true;
            }
        }
        if (found == false)
        {
            return Redirect("/Manager/Staff");
        }
        List<Bill> closed = new List<Bill>();
        List<Bill> cancelled = new List<Bill>();
        foreach (Bill bill in _db.Bills.ToList())
        {
            if (bill.ClosedBy == person.NameTh)
            {
                closed.Add(bill);
            }
            if (bill.IsCancel == true && bill.CancelBy == person.NameTh)
            {
                cancelled.Add(bill);
            }
        }
        ViewBag.Closed = closed;
        ViewBag.Cancelled = cancelled;
        return View(person);
    }

    [HttpGet("/Manager/Report")]
    public IActionResult Report(string from, string to)
    {
        ViewBag.Here = "report";
        DateTime[] range = Range(from, to, true);
        ManagerReport report = BuildReport(range[0], range[1]);
        return View(report);
    }

    [HttpGet("/Manager/Export")]
    public IActionResult Export(string from, string to, string kind)
    {
        DateTime[] range = Range(from, to, true);
        ManagerReport report = BuildReport(range[0], range[1]);
        string body = "";
        string name = "";
        if (kind == "food")
        {
            body = FoodCsv(report);
            name = "manager-food-" + Stamp(range[0]) + "-" + Stamp(range[1]) + ".csv";
        }
        else if (kind == "days")
        {
            body = DayCsv(report);
            name = "manager-days-" + Stamp(range[0]) + "-" + Stamp(range[1]) + ".csv";
        }
        else
        {
            body = BillCsv(report);
            name = "manager-bills-" + Stamp(range[0]) + "-" + Stamp(range[1]) + ".csv";
        }
        Response.Headers.Append("Content-Disposition", "attachment; filename=" + name);
        return Content("\uFEFF" + body, "text/csv; charset=utf-8");
    }

    private void FillMoney(List<Bill> chosen, DateTime start, DateTime end)
    {
        List<Pay> pays = _db.Pays.ToList();
        decimal net = 0;
        int netCount = 0;
        decimal cancelAmount = 0;
        int cancelCount = 0;
        decimal cash = 0;
        decimal prompt = 0;
        decimal card = 0;
        decimal transfer = 0;
        foreach (Bill bill in chosen)
        {
            if (bill.IsCancel == true)
            {
                cancelCount = cancelCount + 1;
                cancelAmount = cancelAmount + bill.Total;
            }
            else
            {
                netCount = netCount + 1;
                net = net + bill.Total;
                foreach (Pay pay in pays)
                {
                    if (pay.OpenId == bill.OpenId)
                    {
                        if (pay.Method == "Cash")
                        {
                            cash = cash + pay.Amount;
                        }
                        else if (pay.Method == "PromptPay")
                        {
                            prompt = prompt + pay.Amount;
                        }
                        else if (pay.Method == "CreditCard")
                        {
                            card = card + pay.Amount;
                        }
                        else if (pay.Method == "Transfer")
                        {
                            transfer = transfer + pay.Amount;
                        }
                    }
                }
            }
        }
        ViewBag.From = start;
        ViewBag.To = end;
        ViewBag.Pays = pays;
        ViewBag.Net = net;
        ViewBag.NetCount = netCount;
        ViewBag.CancelAmount = cancelAmount;
        ViewBag.CancelCount = cancelCount;
        ViewBag.Cash = cash;
        ViewBag.Prompt = prompt;
        ViewBag.Card = card;
        ViewBag.Transfer = transfer;
        ViewBag.PaySum = cash + prompt + card + transfer;
    }

    private List<Bill> BillsIn(DateTime start, DateTime end)
    {
        DateTime until = end.Date.AddDays(1);
        List<Bill> chosen = new List<Bill>();
        foreach (Bill bill in _db.Bills.ToList())
        {
            if (bill.ClosedOn >= start.Date && bill.ClosedOn < until)
            {
                chosen.Add(bill);
            }
        }
        for (int i = 0; i < chosen.Count; i++)
        {
            for (int j = i + 1; j < chosen.Count; j++)
            {
                if (chosen[j].ClosedOn > chosen[i].ClosedOn)
                {
                    Bill temp = chosen[i];
                    chosen[i] = chosen[j];
                    chosen[j] = temp;
                }
            }
        }
        return chosen;
    }

    private ManagerReport BuildReport(DateTime start, DateTime end)
    {
        List<Bill> chosen = BillsIn(start, end);
        List<Pay> pays = _db.Pays.ToList();
        List<OrderFood> orders = _db.OrderFoods.ToList();
        ManagerReport report = new ManagerReport();
        report.From = start.Date;
        report.To = end.Date;
        report.Bills = chosen;
        report.Pays = pays;
        report.Days = new List<PeriodMoney>();
        report.Foods = new List<FoodSale>();
        DateTime cursor = start.Date;
        while (cursor <= end.Date)
        {
            PeriodMoney row = new PeriodMoney();
            row.Start = cursor;
            report.Days.Add(row);
            cursor = cursor.AddDays(1);
        }
        foreach (Bill bill in chosen)
        {
            PeriodMoney day = new PeriodMoney();
            bool dayFound = false;
            foreach (PeriodMoney row in report.Days)
            {
                if (row.Start == bill.ClosedOn.Date)
                {
                    day = row;
                    dayFound = true;
                }
            }
            if (bill.IsCancel == true)
            {
                report.CancelCount = report.CancelCount + 1;
                report.CancelAmount = report.CancelAmount + bill.Total;
                if (dayFound == true)
                {
                    day.CancelCount = day.CancelCount + 1;
                    day.CancelAmount = day.CancelAmount + bill.Total;
                }
            }
            else
            {
                report.NetCount = report.NetCount + 1;
                report.Net = report.Net + bill.Total;
                if (bill.BillType == "Buffet")
                {
                    report.Buffet = report.Buffet + bill.Total;
                }
                else
                {
                    report.Ala = report.Ala + bill.Total;
                }
                if (dayFound == true)
                {
                    day.NetCount = day.NetCount + 1;
                    day.Net = day.Net + bill.Total;
                    if (bill.BillType == "Buffet")
                    {
                        day.Buffet = day.Buffet + bill.Total;
                    }
                    else
                    {
                        day.Ala = day.Ala + bill.Total;
                    }
                }
                foreach (Pay pay in pays)
                {
                    if (pay.OpenId == bill.OpenId)
                    {
                        if (pay.Method == "Cash")
                        {
                            report.Cash = report.Cash + pay.Amount;
                            if (dayFound == true)
                            {
                                day.Cash = day.Cash + pay.Amount;
                            }
                        }
                        else if (pay.Method == "PromptPay")
                        {
                            report.Prompt = report.Prompt + pay.Amount;
                            if (dayFound == true)
                            {
                                day.Prompt = day.Prompt + pay.Amount;
                            }
                        }
                        else if (pay.Method == "CreditCard")
                        {
                            report.Card = report.Card + pay.Amount;
                            if (dayFound == true)
                            {
                                day.Card = day.Card + pay.Amount;
                            }
                        }
                        else if (pay.Method == "Transfer")
                        {
                            report.Transfer = report.Transfer + pay.Amount;
                            if (dayFound == true)
                            {
                                day.Transfer = day.Transfer + pay.Amount;
                            }
                        }
                    }
                }
                foreach (OrderFood line in orders)
                {
                    if (line.OpenId == bill.OpenId && line.FoodStatus != "Cancelled" && line.IsFree == false)
                    {
                        bool named = false;
                        foreach (FoodSale food in report.Foods)
                        {
                            if (food.NameTh == line.NameTh)
                            {
                                food.Qty = food.Qty + line.Quantity;
                                food.Amount = food.Amount + (line.PriceEach * line.Quantity);
                                named = true;
                            }
                        }
                        if (named == false)
                        {
                            FoodSale food = new FoodSale();
                            food.NameTh = line.NameTh;
                            food.Qty = line.Quantity;
                            food.Amount = line.PriceEach * line.Quantity;
                            report.Foods.Add(food);
                        }
                    }
                }
            }
        }
        for (int i = 0; i < report.Foods.Count; i++)
        {
            for (int j = i + 1; j < report.Foods.Count; j++)
            {
                if (report.Foods[j].Amount > report.Foods[i].Amount)
                {
                    FoodSale temp = report.Foods[i];
                    report.Foods[i] = report.Foods[j];
                    report.Foods[j] = temp;
                }
            }
        }
        report.PaySum = report.Cash + report.Prompt + report.Card + report.Transfer;
        return report;
    }

    private string PayText(Bill bill, List<Pay> pays)
    {
        string text = "";
        foreach (Pay pay in pays)
        {
            if (pay.OpenId == bill.OpenId)
            {
                string bit = MethodName(pay.Method) + " " + pay.Amount.ToString("N2");
                if (text == "")
                {
                    text = bit;
                }
                else
                {
                    text = text + " / " + bit;
                }
            }
        }
        return text;
    }

    private string MethodName(string method)
    {
        if (method == "Cash")
        {
            return "เงินสด";
        }
        if (method == "PromptPay")
        {
            return "พร้อมเพย์";
        }
        if (method == "CreditCard")
        {
            return "บัตรเครดิต";
        }
        if (method == "Transfer")
        {
            return "โอนเงิน";
        }
        return method;
    }

    private DateTime[] Range(string from, string to, bool month)
    {
        DateTime start = DateTime.Today;
        if (month == true)
        {
            start = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        }
        DateTime end = DateTime.Today;
        start = ReadDay(from, start);
        end = ReadDay(to, end);
        if (start > end)
        {
            DateTime swap = start;
            start = end;
            end = swap;
        }
        DateTime[] both = new DateTime[2];
        both[0] = start;
        both[1] = end;
        return both;
    }

    private DateTime ReadDay(string text, DateTime fallback)
    {
        if (text == null || text == "")
        {
            return fallback;
        }
        string[] part = text.Split('-');
        if (part.Length != 3)
        {
            return fallback;
        }
        int year = 0;
        int month = 0;
        int day = 0;
        bool yearOk = int.TryParse(part[0], out year);
        bool monthOk = int.TryParse(part[1], out month);
        bool dayOk = int.TryParse(part[2], out day);
        if (yearOk == false || monthOk == false || dayOk == false)
        {
            return fallback;
        }
        if (year < 1 || month < 1 || month > 12)
        {
            return fallback;
        }
        if (day < 1 || day > DateTime.DaysInMonth(year, month))
        {
            return fallback;
        }
        return new DateTime(year, month, day);
    }

    private string BillCsv(ManagerReport report)
    {
        string text = "";
        text = text + "วันที่ปิด,เวลา,โต๊ะ,แบบ,วิธีจ่าย,ยอด,สถานะ,ผู้ปิดบิล,เหตุผลยกเลิก,ผู้ยกเลิก\r\n";
        foreach (Bill bill in report.Bills)
        {
            string kind = "อาลาคาร์ต";
            if (bill.BillType == "Buffet")
            {
                kind = "บุฟเฟต์";
            }
            string status = "ปกติ";
            if (bill.IsCancel == true)
            {
                status = "ยกเลิก";
            }
            string closedBy = "";
            if (bill.ClosedBy != null)
            {
                closedBy = bill.ClosedBy;
            }
            string why = "";
            if (bill.CancelWhy != null)
            {
                why = bill.CancelWhy;
            }
            string cancelBy = "";
            if (bill.CancelBy != null)
            {
                cancelBy = bill.CancelBy;
            }
            text = text + Csv(new string[]
            {
                Iso(bill.ClosedOn),
                Clock(bill.ClosedOn),
                bill.TableId.ToString(),
                kind,
                PayText(bill, report.Pays),
                Money(bill.Total),
                status,
                closedBy,
                why,
                cancelBy
            }) + "\r\n";
        }
        return text;
    }

    private string DayCsv(ManagerReport report)
    {
        string text = "";
        text = text + "วัน,จำนวนบิลสุทธิ,ยอดสุทธิ,จำนวนยกเลิก,ยอดยกเลิก,เงินสด,พร้อมเพย์,บัตร,โอน,บุฟเฟต์,อาลาคาร์ต\r\n";
        foreach (PeriodMoney day in report.Days)
        {
            text = text + Csv(new string[]
            {
                Iso(day.Start),
                day.NetCount.ToString(),
                Money(day.Net),
                day.CancelCount.ToString(),
                Money(day.CancelAmount),
                Money(day.Cash),
                Money(day.Prompt),
                Money(day.Card),
                Money(day.Transfer),
                Money(day.Buffet),
                Money(day.Ala)
            }) + "\r\n";
        }
        return text;
    }

    private string FoodCsv(ManagerReport report)
    {
        string text = "";
        text = text + "อาหาร,จำนวน,ยอด\r\n";
        foreach (FoodSale food in report.Foods)
        {
            text = text + Csv(new string[]
            {
                food.NameTh,
                food.Qty.ToString(),
                Money(food.Amount)
            }) + "\r\n";
        }
        return text;
    }

    private string Money(decimal amount)
    {
        decimal rounded = Math.Round(amount, 2);
        long satang = (long)Math.Round(rounded * 100);
        bool minus = false;
        if (satang < 0)
        {
            minus = true;
            satang = 0 - satang;
        }
        long baht = satang / 100;
        int tail = (int)(satang % 100);
        string text = baht.ToString() + "." + Two(tail);
        if (minus == true)
        {
            text = "-" + text;
        }
        return text;
    }

    private string Iso(DateTime day)
    {
        return day.Year.ToString() + "-" + Two(day.Month) + "-" + Two(day.Day);
    }

    private string Stamp(DateTime day)
    {
        return day.Year.ToString() + Two(day.Month) + Two(day.Day);
    }

    private string Clock(DateTime day)
    {
        return Two(day.Hour) + ":" + Two(day.Minute);
    }

    private string Two(int number)
    {
        if (number < 10)
        {
            return "0" + number.ToString();
        }
        return number.ToString();
    }

    private string Csv(string[] cells)
    {
        string line = "";
        for (int i = 0; i < cells.Length; i++)
        {
            if (i > 0)
            {
                line = line + ",";
            }
            string value = cells[i];
            if (value == null)
            {
                value = "";
            }
            string safe = value.Replace("\"", "\"\"");
            bool quote = false;
            if (safe.Contains(",") == true || safe.Contains("\"") == true)
            {
                quote = true;
            }
            if (quote == true)
            {
                line = line + "\"" + safe + "\"";
            }
            else
            {
                line = line + safe;
            }
        }
        return line;
    }
}

public class DishCount
{
    public string NameTh { get; set; } = "";

    public int Qty { get; set; }
}

public class FoodSale
{
    public string NameTh { get; set; } = "";

    public int Qty { get; set; }

    public decimal Amount { get; set; }
}

public class ManagerReport
{
    public DateTime From { get; set; }

    public DateTime To { get; set; }

    public decimal Net { get; set; }

    public int NetCount { get; set; }

    public decimal CancelAmount { get; set; }

    public int CancelCount { get; set; }

    public decimal Buffet { get; set; }

    public decimal Ala { get; set; }

    public decimal Cash { get; set; }

    public decimal Prompt { get; set; }

    public decimal Card { get; set; }

    public decimal Transfer { get; set; }

    public decimal PaySum { get; set; }

    public List<Bill> Bills { get; set; } = new List<Bill>();

    public List<Pay> Pays { get; set; } = new List<Pay>();

    public List<PeriodMoney> Days { get; set; } = new List<PeriodMoney>();

    public List<FoodSale> Foods { get; set; } = new List<FoodSale>();
}
