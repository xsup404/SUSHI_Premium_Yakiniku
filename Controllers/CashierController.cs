using CSI402.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SUSHI_Premium_Yakiniku.Controllers;

[Authorize(Roles = "Cashier")]
public class CashierController : Controller
{
    private readonly Csi402dbContext _db;

    public CashierController(Csi402dbContext db)
    {
        _db = db;
    }

    [HttpGet("/Cashier/Checkout")]
    public IActionResult Checkout(int pick)
    {
        return ShowCheckout("", pick);
    }

    [HttpPost("/Cashier/Checkout")]
    [ValidateAntiForgeryToken]
    public IActionResult Checkout(string openId, string promo, string discountPercent, string discountBaht, string method, string received)
    {
        Guid id = Guid.Empty;
        bool idOk = Guid.TryParse(openId, out id);
        if (idOk == false)
        {
            return ShowCheckout("ไม่พบโต๊ะนี้", 0);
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
            return ShowCheckout("ไม่พบโต๊ะนี้", 0);
        }

        List<Bill> bills = _db.Bills.ToList();
        foreach (Bill old in bills)
        {
            if (old.OpenId == open.Id)
            {
                return ShowCheckout("โต๊ะนี้ปิดบิลแล้ว", open.TableId);
            }
        }

        if (promo == null)
        {
            promo = "";
        }
        if (discountPercent == null)
        {
            discountPercent = "";
        }
        discountPercent = discountPercent.Trim();
        if (discountBaht == null)
        {
            discountBaht = "";
        }
        discountBaht = discountBaht.Trim();
        if (method == null)
        {
            method = "";
        }
        if (received == null)
        {
            received = "";
        }
        received = received.Trim();

        decimal percent = 0;
        decimal baht = 0;
        string discountName = "";
        if (promo == "birth")
        {
            percent = 5;
            discountName = "ส่วนลดวันเกิด 5%";
        }
        else if (promo == "run")
        {
            baht = 100;
            discountName = "ส่วนลดวิ่ง 100 บาท";
        }
        else if (promo == "custom")
        {
            if (discountPercent != "")
            {
                bool percentOk = decimal.TryParse(discountPercent, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out percent);
                if (percentOk == false)
                {
                    return ShowCheckout("ส่วนลดเปอร์เซ็นต์ไม่ถูกต้อง", open.TableId);
                }
            }
            if (discountBaht != "")
            {
                bool bahtOk = decimal.TryParse(discountBaht, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out baht);
                if (bahtOk == false)
                {
                    return ShowCheckout("ส่วนลดบาทไม่ถูกต้อง", open.TableId);
                }
            }
            if (percent < 0 || baht < 0)
            {
                return ShowCheckout("ส่วนลดต้องไม่ติดลบ", open.TableId);
            }
            if (percent > 100)
            {
                return ShowCheckout("ส่วนลดต้องไม่เกิน 100%", open.TableId);
            }
            if (percent > 0 && baht > 0)
            {
                discountName = "ส่วนลด " + percent.ToString("0.##") + "% และ " + baht.ToString("N0") + " บาท";
            }
            else if (percent > 0)
            {
                discountName = "ส่วนลด " + percent.ToString("0.##") + "%";
            }
            else if (baht > 0)
            {
                discountName = "ส่วนลด " + baht.ToString("N0") + " บาท";
            }
        }

        if (method != "Cash" && method != "PromptPay")
        {
            return ShowCheckout("เลือกวิธีจ่าย", open.TableId);
        }

        decimal serviceFee = 0;
        decimal vat = 0;
        List<Setting> settings = _db.Settings.ToList();
        foreach (Setting item in settings)
        {
            serviceFee = item.ServiceFee;
            vat = item.Vat;
        }

        decimal subtotal = SumFood(open);
        decimal discount = subtotal * percent / 100;
        discount = discount + baht;
        if (discount < 0)
        {
            discount = 0;
        }
        if (discount > subtotal)
        {
            discount = subtotal;
        }
        discount = Math.Round(discount, 2);
        decimal after = subtotal - discount;
        decimal serviceAmount = Math.Round(after * serviceFee / 100, 2);
        decimal vatAmount = Math.Round((after + serviceAmount) * vat / 100, 2);
        decimal total = after + serviceAmount + vatAmount;
        total = Math.Round(total, 2);

        decimal cash = 0;
        if (method == "Cash")
        {
            bool cashOk = decimal.TryParse(received, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out cash);
            if (received == "" || cashOk == false)
            {
                return ShowCheckout("กรอกเงินที่รับ", open.TableId);
            }
            if (cash < total)
            {
                return ShowCheckout("เงินที่รับไม่พอ", open.TableId);
            }
        }

        Bill bill = new Bill();
        bill.OpenId = open.Id;
        bill.TableId = open.TableId;
        bill.Total = total;
        bill.BillType = open.SitType;
        bill.Adults = open.Adults;
        bill.Children = open.Children;
        bill.ClosedOn = DateTime.Now;
        bill.IsCancel = false;
        string who = "";
        if (User.Identity != null && User.Identity.Name != null)
        {
            who = User.Identity.Name;
        }
        bill.ClosedBy = who;
        if (discountName != "")
        {
            bill.TaxName = discountName;
        }
        _db.Bills.Add(bill);
        _db.SaveChanges();

        Pay pay = new Pay();
        pay.OpenId = open.Id;
        pay.Method = method;
        pay.Amount = total;
        _db.Pays.Add(pay);

        List<ShopTable> tables = _db.ShopTables.ToList();
        foreach (ShopTable table in tables)
        {
            if (table.OpenId == open.Id)
            {
                table.OpenId = null;
            }
        }

        _db.SaveChanges();

        string paid = "ปิดบิลโต๊ะ " + open.TableId + " แล้ว ยอด " + total.ToString("N2") + " บาท";
        if (method == "Cash")
        {
            decimal change = cash - total;
            paid = paid + " รับ " + cash.ToString("N2") + " ทอน " + change.ToString("N2");
        }
        TempData["Paid"] = paid;
        return RedirectToAction("Checkout");
    }

    private IActionResult ShowCheckout(string error, int pick)
    {
        ViewBag.Error = error;
        ViewBag.Pick = pick;
        ViewBag.Opens = _db.OpenTables.ToList();
        ViewBag.Orders = _db.OrderFoods.ToList();
        ViewBag.Buffets = _db.Buffets.ToList();
        ViewBag.Members = _db.Members.ToList();

        bool birthOn = false;
        bool runOn = false;
        List<Promo> promos = _db.Promos.ToList();
        foreach (Promo item in promos)
        {
            if (item.Active == true && item.Id == 1)
            {
                birthOn = true;
            }
            if (item.Active == true && item.Id == 2)
            {
                runOn = true;
            }
        }
        ViewBag.BirthOn = birthOn;
        ViewBag.RunOn = runOn;

        decimal serviceFee = 0;
        decimal vat = 0;
        List<Setting> settings = _db.Settings.ToList();
        foreach (Setting item in settings)
        {
            serviceFee = item.ServiceFee;
            vat = item.Vat;
        }
        ViewBag.ServiceFee = serviceFee;
        ViewBag.Vat = vat;

        string paid = "";
        if (TempData["Paid"] != null)
        {
            paid = TempData["Paid"].ToString();
        }
        ViewBag.Paid = paid;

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
        return View("Checkout", tables);
    }

    private decimal SumFood(OpenTable open)
    {
        decimal sum = 0;
        List<OrderFood> orders = _db.OrderFoods.ToList();
        foreach (OrderFood line in orders)
        {
            if (line.OpenId == open.Id)
            {
                sum = sum + (line.PriceEach * line.Quantity);
            }
        }

        if (open.SitType == "Buffet" && open.BuffetPrice != null)
        {
            int price = open.BuffetPrice.Value;
            sum = sum + (price * open.Adults);
            int half = price / 2;
            sum = sum + (half * open.Children);
        }

        return sum;
    }
}
