using CSI402.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SUSHI_Premium_Yakiniku.Controllers;

[Authorize(Roles = "Staff")]
public class StaffController : Controller
{
    private readonly Csi402dbContext _db;

    public StaffController(Csi402dbContext db)
    {
        _db = db;
    }

    [HttpGet("/Staff/Tables")]
    public IActionResult Tables(int pick)
    {
        return ShowTables("", pick);
    }

    [HttpPost("/Staff/Tables")]
    [ValidateAntiForgeryToken]
    public IActionResult Tables(int tableId, int adults, int children, string sitType, int buffetPrice, string memberCode)
    {
        if (sitType == null)
        {
            sitType = "";
        }

        if (adults < 1)
        {
            return ShowTables("กรอกจำนวนผู้ใหญ่อย่างน้อย 1 คน", tableId);
        }
        if (sitType != "Buffet" && sitType != "AlaCarte")
        {
            return ShowTables("เลือกบุฟเฟต์หรืออาลาคาร์ต", tableId);
        }

        List<ShopTable> tables = _db.ShopTables.ToList();
        ShopTable table = new ShopTable();
        bool found = false;
        foreach (ShopTable item in tables)
        {
            if (item.Id == tableId)
            {
                table = item;
                found = true;
            }
        }
        if (found == false)
        {
            return ShowTables("ไม่พบโต๊ะนี้", 0);
        }
        if (table.OpenId != null)
        {
            return ShowTables("โต๊ะนี้เปิดอยู่แล้ว", tableId);
        }

        if (sitType == "Buffet")
        {
            List<Buffet> buffets = _db.Buffets.ToList();
            bool priceOk = false;
            foreach (Buffet buffet in buffets)
            {
                if (buffet.Price == buffetPrice)
                {
                    priceOk = true;
                }
            }
            if (priceOk == false)
            {
                return ShowTables("เลือกแพ็กเกจบุฟเฟต์", tableId);
            }
        }

        OpenTable open = new OpenTable();
        open.Id = Guid.NewGuid();
        open.TableId = tableId;
        open.SitType = sitType;
        open.Adults = adults;
        open.Children = children;
        open.StartedAt = DateTime.Now;
        open.SitMinutes = 0;
        open.MoreMinutes = 0;
        open.StopOrderAt = 0;
        int sitMinutes = 120;
        int stopOrderAt = 20;
        List<Setting> settings = _db.Settings.ToList();
        foreach (Setting setting in settings)
        {
            sitMinutes = setting.SitMinutes;
            stopOrderAt = setting.StopOrderAt;
        }
        if (sitType == "Buffet")
        {
            open.SitMinutes = sitMinutes;
            open.StopOrderAt = stopOrderAt;
        }
        open.QrCode = "T" + tableId;
        open.AskBill = false;
        open.BirthdayDiscount = false;
        open.Run5kmDiscount = false;
        if (memberCode == null)
        {
            memberCode = "";
        }
        memberCode = memberCode.Trim();
        if (memberCode != "")
        {
            List<Member> members = _db.Members.ToList();
            Member member = new Member();
            bool foundMember = false;
            foreach (Member item in members)
            {
                if (item.Code == memberCode)
                {
                    member = item;
                    foundMember = true;
                }
            }
            if (foundMember == false)
            {
                return ShowTables("ไม่พบรหัสสมาชิก", tableId);
            }
            open.MemberCode = member.Code;
            if (member.BirthMonth == DateTime.Now.Month)
            {
                open.BirthdayDiscount = true;
            }
        }
        if (sitType == "Buffet")
        {
            open.BuffetPrice = buffetPrice;
        }

        _db.OpenTables.Add(open);
        _db.SaveChanges();

        table.OpenId = open.Id;
        _db.SaveChanges();

        return Redirect("/Staff/Tables?pick=" + tableId);
    }

    private IActionResult ShowTables(string error, int pick)
    {
        ViewBag.Error = error;
        ViewBag.Pick = pick;
        ViewBag.Opens = _db.OpenTables.ToList();
        ViewBag.Buffets = _db.Buffets.ToList();
        ViewBag.Members = _db.Members.ToList();
        int sitMinutes = 120;
        int stopOrderAt = 20;
        List<Setting> settings = _db.Settings.ToList();
        foreach (Setting setting in settings)
        {
            sitMinutes = setting.SitMinutes;
            stopOrderAt = setting.StopOrderAt;
        }
        ViewBag.SitMinutes = sitMinutes;
        ViewBag.StopOrderAt = stopOrderAt;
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
        if (tables.Count == 0)
        {
            for (int i = 1; i <= 10; i++)
            {
                ShopTable table = new ShopTable();
                table.Id = i;
                _db.ShopTables.Add(table);
            }
            _db.SaveChanges();
            tables = _db.ShopTables.ToList();
        }
        return View("Tables", tables);
    }
}
