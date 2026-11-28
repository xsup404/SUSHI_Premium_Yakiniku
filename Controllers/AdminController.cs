using CSI402.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SUSHI_Premium_Yakiniku.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly Csi402dbContext _db;

    public AdminController(Csi402dbContext db)
    {
        _db = db;
    }

    [HttpGet("/Admin/Members")]
    public IActionResult Members(string edit)
    {
        if (edit == null)
        {
            edit = "";
        }
        ViewBag.Edit = edit.Trim();
        return View(LoadMembers());
    }

    [HttpPost("/Admin/Members")]
    [ValidateAntiForgeryToken]
    public IActionResult Members(string code, string nameTh, string contact, string gender, int birthMonth)
    {
        if (code == null)
        {
            code = "";
        }
        code = code.Trim();
        ViewBag.Edit = code;
        if (nameTh == null)
        {
            nameTh = "";
        }
        nameTh = nameTh.Trim();
        if (contact == null)
        {
            contact = "";
        }
        contact = contact.Trim();
        if (gender == null)
        {
            gender = "";
        }
        if (nameTh == "")
        {
            ViewBag.Error = "กรอกชื่อ";
            return View(LoadMembers());
        }
        if (contact == "")
        {
            ViewBag.Error = "กรอกโทรหรืออีเมล";
            return View(LoadMembers());
        }
        if (birthMonth < 1 || birthMonth > 12)
        {
            ViewBag.Error = "เลือกเดือนเกิด";
            return View(LoadMembers());
        }
        if (gender != "ชาย" && gender != "หญิง" && gender != "ไม่ระบุ")
        {
            ViewBag.Error = "เลือกเพศ";
            return View(LoadMembers());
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
            if (item.Code != code && item.Contact == contact)
            {
                ViewBag.Error = "โทรหรืออีเมลนี้มีแล้ว";
                return View(LoadMembers());
            }
        }
        if (found == false)
        {
            ViewBag.Error = "ไม่พบสมาชิก";
            return View(LoadMembers());
        }

        member.NameTh = nameTh;
        member.Contact = contact;
        member.Gender = gender;
        member.BirthMonth = (sbyte)birthMonth;
        _db.SaveChanges();
        return RedirectToAction("Members");
    }

    [HttpPost("/Admin/Members/Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult MembersDelete(string code)
    {
        if (code == null)
        {
            code = "";
        }
        code = code.Trim();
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
            ViewBag.Error = "ไม่พบสมาชิก";
            return View("Members", LoadMembers());
        }
        List<OpenTable> tables = _db.OpenTables.ToList();
        foreach (OpenTable table in tables)
        {
            if (table.MemberCode == code)
            {
                ViewBag.Error = "สมาชิกนี้ผูกกับโต๊ะแล้ว ลบไม่ได้";
                return View("Members", LoadMembers());
            }
        }
        _db.Members.Remove(member);
        _db.SaveChanges();
        return RedirectToAction("Members");
    }

    [HttpPost("/Admin/Members/Add")]
    [ValidateAntiForgeryToken]
    public IActionResult MembersAdd(string code, string nameTh, string contact, string gender, int birthMonth, string password)
    {
        ViewBag.Edit = "new";
        if (code == null)
        {
            code = "";
        }
        code = code.Trim();
        if (nameTh == null)
        {
            nameTh = "";
        }
        nameTh = nameTh.Trim();
        if (contact == null)
        {
            contact = "";
        }
        contact = contact.Trim();
        if (gender == null)
        {
            gender = "";
        }
        if (password == null)
        {
            password = "";
        }
        if (code == "")
        {
            ViewBag.Error = "กรอกรหัส";
            return View("Members", LoadMembers());
        }
        if (code.Length > 10)
        {
            ViewBag.Error = "รหัสยาวเกิน 10 ตัว";
            return View("Members", LoadMembers());
        }
        if (nameTh == "")
        {
            ViewBag.Error = "กรอกชื่อ";
            return View("Members", LoadMembers());
        }
        if (contact == "")
        {
            ViewBag.Error = "กรอกโทรหรืออีเมล";
            return View("Members", LoadMembers());
        }
        if (password == "")
        {
            ViewBag.Error = "กรอกรหัสผ่าน";
            return View("Members", LoadMembers());
        }
        if (birthMonth < 1 || birthMonth > 12)
        {
            ViewBag.Error = "เลือกเดือนเกิด";
            return View("Members", LoadMembers());
        }
        if (gender != "ชาย" && gender != "หญิง" && gender != "ไม่ระบุ")
        {
            ViewBag.Error = "เลือกเพศ";
            return View("Members", LoadMembers());
        }
        List<Member> members = _db.Members.ToList();
        foreach (Member item in members)
        {
            if (item.Code == code)
            {
                ViewBag.Error = "รหัสนี้มีแล้ว";
                return View("Members", LoadMembers());
            }
            if (item.Contact == contact)
            {
                ViewBag.Error = "โทรหรืออีเมลนี้มีแล้ว";
                return View("Members", LoadMembers());
            }
        }
        Member member = new Member();
        member.Code = code;
        member.NameTh = nameTh;
        member.Contact = contact;
        member.Gender = gender;
        member.BirthMonth = (sbyte)birthMonth;
        member.Password = password;
        member.Agree = true;
        member.CreatedOn = DateTime.Now;
        _db.Members.Add(member);
        _db.SaveChanges();
        return RedirectToAction("Members");
    }

    [HttpGet("/Admin/Menu")]
    public IActionResult Menu(string edit)
    {
        if (edit == null)
        {
            edit = "";
        }
        return ShowMenu("", edit.Trim());
    }

    [HttpPost("/Admin/Menu")]
    [ValidateAntiForgeryToken]
    public IActionResult Menu(string nameTh, decimal price, string category, int buffetFrom)
    {
        if (nameTh == null)
        {
            nameTh = "";
        }
        nameTh = nameTh.Trim();
        if (category == null)
        {
            category = "";
        }
        category = category.Trim();
        if (nameTh == "")
        {
            return ShowMenu("กรอกชื่อเมนู", "new");
        }
        if (price < 0)
        {
            return ShowMenu("ราคาต้องไม่ติดลบ", "new");
        }
        if (category == "")
        {
            category = "ทั่วไป";
        }

        Food food = new Food();
        food.NameTh = nameTh;
        food.NameEn = nameTh;
        food.Category = category;
        food.DescriptionTh = "";
        food.ImageUrl = "";
        food.SinglePrice = price;
        food.IsA5Wagyu = false;
        food.IsFree = false;
        food.IsDrink = false;
        if (category == "เครื่องดื่ม")
        {
            food.IsDrink = true;
        }
        food.IsEmpty = false;
        food.IsStop = false;
        if (buffetFrom > 0)
        {
            food.BuffetFrom = buffetFrom;
        }
        _db.Foods.Add(food);
        _db.SaveChanges();
        return RedirectToAction("Menu");
    }

    [HttpPost("/Admin/Menu/Edit")]
    [ValidateAntiForgeryToken]
    public IActionResult MenuEdit(int id, string nameTh, decimal price, string category, int buffetFrom, string turn)
    {
        if (nameTh == null)
        {
            nameTh = "";
        }
        nameTh = nameTh.Trim();
        if (category == null)
        {
            category = "";
        }
        category = category.Trim();
        if (nameTh == "")
        {
            return ShowMenu("กรอกชื่อเมนู", id.ToString());
        }
        if (price < 0)
        {
            return ShowMenu("ราคาต้องไม่ติดลบ", id.ToString());
        }
        if (category == "")
        {
            category = "ทั่วไป";
        }

        List<Food> foods = _db.Foods.ToList();
        Food food = new Food();
        bool found = false;
        foreach (Food item in foods)
        {
            if (item.Id == id)
            {
                food = item;
                found = true;
            }
        }
        if (found == false)
        {
            return ShowMenu("ไม่พบเมนูนี้", id.ToString());
        }

        food.NameTh = nameTh;
        food.Category = category;
        food.SinglePrice = price;
        food.IsDrink = false;
        if (category == "เครื่องดื่ม")
        {
            food.IsDrink = true;
        }
        food.IsStop = false;
        if (turn == "stop")
        {
            food.IsStop = true;
        }
        food.BuffetFrom = null;
        if (buffetFrom > 0)
        {
            food.BuffetFrom = buffetFrom;
        }
        _db.SaveChanges();
        return RedirectToAction("Menu");
    }

    [HttpPost("/Admin/Menu/Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult MenuDelete(int id)
    {
        List<OrderFood> orders = _db.OrderFoods.ToList();
        foreach (OrderFood line in orders)
        {
            if (line.FoodId == id)
            {
                return ShowMenu("เมนูนี้มีออเดอร์แล้ว ปิดขายแทนการลบ");
            }
        }

        List<Food> foods = _db.Foods.ToList();
        foreach (Food item in foods)
        {
            if (item.Id == id)
            {
                _db.Foods.Remove(item);
            }
        }
        _db.SaveChanges();
        return RedirectToAction("Menu");
    }

    [HttpGet("/Admin/Store")]
    public IActionResult Store(string edit)
    {
        if (edit == null)
        {
            edit = "";
        }
        return ShowStore("", edit.Trim());
    }

    [HttpPost("/Admin/Settings")]
    [ValidateAntiForgeryToken]
    public IActionResult Settings(int sitMinutes, int stopOrderAt, decimal serviceFee, decimal vat, string bossCode)
    {
        if (bossCode == null)
        {
            bossCode = "";
        }
        bossCode = bossCode.Trim();
        if (sitMinutes < 1)
        {
            return ShowStore("เวลานั่งต้องมากกว่า 0");
        }
        if (stopOrderAt < 0 || stopOrderAt >= sitMinutes)
        {
            return ShowStore("เวลางดสั่งต้องน้อยกว่าเวลานั่ง");
        }
        if (serviceFee < 0 || serviceFee > 100 || vat < 0 || vat > 100)
        {
            return ShowStore("ค่าบริการและภาษีต้องอยู่ระหว่าง 0 ถึง 100");
        }
        if (bossCode == "")
        {
            bossCode = "BOSS";
        }
        if (bossCode.Length > 10)
        {
            return ShowStore("รหัสผู้จัดการยาวได้ไม่เกิน 10 ตัว");
        }

        List<Setting> settings = _db.Settings.ToList();
        if (settings.Count == 0)
        {
            Setting created = new Setting();
            created.Id = 1;
            created.SitMinutes = sitMinutes;
            created.StopOrderAt = stopOrderAt;
            created.ServiceFee = serviceFee;
            created.Vat = vat;
            created.BossCode = bossCode;
            _db.Settings.Add(created);
        }
        else
        {
            foreach (Setting item in settings)
            {
                item.SitMinutes = sitMinutes;
                item.StopOrderAt = stopOrderAt;
                item.ServiceFee = serviceFee;
                item.Vat = vat;
                item.BossCode = bossCode;
            }
        }
        _db.SaveChanges();
        return RedirectToAction("Store");
    }

    [HttpPost("/Admin/Store")]
    [ValidateAntiForgeryToken]
    public IActionResult Store(int oldPrice, int newPrice, string nameTh, string headlineTh)
    {
        if (nameTh == null)
        {
            nameTh = "";
        }
        nameTh = nameTh.Trim();
        if (headlineTh == null)
        {
            headlineTh = "";
        }
        headlineTh = headlineTh.Trim();
        if (nameTh == "")
        {
            return ShowStore("กรอกชื่อแพ็กเกจ", oldPrice.ToString());
        }
        if (newPrice < 1)
        {
            return ShowStore("ราคาต้องมากกว่า 0", oldPrice.ToString());
        }

        List<Buffet> buffets = _db.Buffets.ToList();
        Buffet buffet = new Buffet();
        bool found = false;
        foreach (Buffet item in buffets)
        {
            if (item.Price == oldPrice)
            {
                buffet = item;
                found = true;
            }
        }
        if (found == false)
        {
            return ShowStore("ไม่พบแพ็กเกจนี้", oldPrice.ToString());
        }

        buffet.NameTh = nameTh;
        buffet.NameEn = nameTh;
        buffet.HeadlineTh = headlineTh;
        if (newPrice == oldPrice)
        {
            _db.SaveChanges();
            return RedirectToAction("Store");
        }

        foreach (Buffet item in buffets)
        {
            if (item.Price == newPrice)
            {
                return ShowStore("ราคานี้มีแพ็กเกจแล้ว", oldPrice.ToString());
            }
        }

        bool used = false;
        List<OpenTable> opens = _db.OpenTables.ToList();
        foreach (OpenTable open in opens)
        {
            if (open.BuffetPrice != null && open.BuffetPrice == oldPrice)
            {
                used = true;
            }
        }
        List<Food> foods = _db.Foods.ToList();
        foreach (Food food in foods)
        {
            if (food.BuffetFrom != null && food.BuffetFrom == oldPrice)
            {
                used = true;
            }
        }
        List<BuffetText> texts = _db.BuffetTexts.ToList();
        foreach (BuffetText text in texts)
        {
            if (text.TierPrice == oldPrice)
            {
                used = true;
            }
        }
        if (used == true)
        {
            _db.SaveChanges();
            return ShowStore("แพ็กเกจนี้ถูกใช้แล้ว บันทึกชื่อให้แล้ว แต่เปลี่ยนราคาไม่ได้", oldPrice.ToString());
        }

        string code = buffet.Code;
        _db.Buffets.Remove(buffet);
        _db.SaveChanges();
        Buffet created = new Buffet();
        created.Price = newPrice;
        created.Code = code;
        created.NameTh = nameTh;
        created.NameEn = nameTh;
        created.HeadlineTh = headlineTh;
        _db.Buffets.Add(created);
        _db.SaveChanges();
        return RedirectToAction("Store");
    }

    [HttpPost("/Admin/Store/Add")]
    [ValidateAntiForgeryToken]
    public IActionResult AddBuffet(int price, string code, string nameTh, string headlineTh)
    {
        if (code == null)
        {
            code = "";
        }
        code = code.Trim();
        if (nameTh == null)
        {
            nameTh = "";
        }
        nameTh = nameTh.Trim();
        if (headlineTh == null)
        {
            headlineTh = "";
        }
        headlineTh = headlineTh.Trim();
        if (price < 1)
        {
            return ShowStore("ราคาต้องมากกว่า 0", "new");
        }
        if (code == "" || nameTh == "")
        {
            return ShowStore("กรอกรหัสและชื่อแพ็กเกจ", "new");
        }

        List<Buffet> buffets = _db.Buffets.ToList();
        foreach (Buffet item in buffets)
        {
            if (item.Price == price || item.Code == code)
            {
                return ShowStore("รหัสหรือราคานี้มีแล้ว", "new");
            }
        }

        Buffet created = new Buffet();
        created.Price = price;
        created.Code = code;
        created.NameTh = nameTh;
        created.NameEn = nameTh;
        created.HeadlineTh = headlineTh;
        _db.Buffets.Add(created);
        _db.SaveChanges();
        return RedirectToAction("Store");
    }

    [HttpPost("/Admin/Store/Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteBuffet(int price)
    {
        List<Buffet> buffets = _db.Buffets.ToList();
        Buffet buffet = new Buffet();
        bool found = false;
        foreach (Buffet item in buffets)
        {
            if (item.Price == price)
            {
                buffet = item;
                found = true;
            }
        }
        if (found == false)
        {
            return ShowStore("ไม่พบแพ็กเกจนี้");
        }
        List<OpenTable> opens = _db.OpenTables.ToList();
        foreach (OpenTable open in opens)
        {
            if (open.BuffetPrice != null && open.BuffetPrice == price)
            {
                return ShowStore("แพ็กเกจนี้ถูกใช้แล้ว ลบไม่ได้");
            }
        }
        List<Food> foods = _db.Foods.ToList();
        foreach (Food food in foods)
        {
            if (food.BuffetFrom != null && food.BuffetFrom == price)
            {
                return ShowStore("แพ็กเกจนี้ถูกใช้แล้ว ลบไม่ได้");
            }
        }
        List<BuffetText> texts = _db.BuffetTexts.ToList();
        foreach (BuffetText text in texts)
        {
            if (text.TierPrice == price)
            {
                return ShowStore("แพ็กเกจนี้ถูกใช้แล้ว ลบไม่ได้");
            }
        }
        _db.Buffets.Remove(buffet);
        _db.SaveChanges();
        return RedirectToAction("Store");
    }

    [HttpGet("/Admin/Promo")]
    public IActionResult Promo()
    {
        List<Promo> promos = _db.Promos.ToList();
        return View(promos);
    }

    [HttpPost("/Admin/Promo")]
    [ValidateAntiForgeryToken]
    public IActionResult Promo(int id, string turn)
    {
        List<Promo> promos = _db.Promos.ToList();
        foreach (Promo item in promos)
        {
            if (item.Id == id)
            {
                item.Active = true;
                if (turn == "off")
                {
                    item.Active = false;
                }
            }
        }
        _db.SaveChanges();
        return RedirectToAction("Promo");
    }

    [HttpGet("/Admin/Users")]
    public IActionResult Users(string edit)
    {
        if (edit == null)
        {
            edit = "";
        }
        ViewBag.Edit = edit.Trim();
        return View(LoadStaff());
    }

    [HttpPost("/Admin/Users")]
    [ValidateAntiForgeryToken]
    public IActionResult Users(int id, string nameTh, string username, string password, string role, string department)
    {
        if (nameTh == null)
        {
            nameTh = "";
        }
        nameTh = nameTh.Trim();
        if (username == null)
        {
            username = "";
        }
        username = username.Trim();
        if (password == null)
        {
            password = "";
        }
        if (role == null)
        {
            role = "";
        }
        if (department == null)
        {
            department = "";
        }
        department = department.Trim();
        if (id == 0)
        {
            ViewBag.Edit = "new";
        }
        else
        {
            ViewBag.Edit = id.ToString();
        }

        if (nameTh == "")
        {
            ViewBag.Error = "กรอกชื่อพนักงาน";
            return View(LoadStaff());
        }
        if (username == "")
        {
            ViewBag.Error = "กรอกชื่อบัญชี";
            return View(LoadStaff());
        }
        if (id == 0 && password == "")
        {
            ViewBag.Error = "กรอกรหัสผ่าน";
            return View(LoadStaff());
        }
        if (role != "Staff" && role != "Cashier" && role != "Kitchen" && role != "Manager" && role != "Admin" && role != "Accountant")
        {
            ViewBag.Error = "เลือกหน้าที่";
            return View(LoadStaff());
        }

        List<Staff> staff = LoadStaff();
        foreach (Staff item in staff)
        {
            if (item.Username == username && item.Id != id)
            {
                ViewBag.Error = "บัญชีนี้มีแล้ว";
                return View(staff);
            }
        }

        if (department == "")
        {
            if (role == "Kitchen")
            {
                department = "ครัว";
            }
            else if (role == "Cashier")
            {
                department = "แคชเชียร์";
            }
            else if (role == "Manager")
            {
                department = "จัดการ";
            }
            else if (role == "Admin")
            {
                department = "ระบบ";
            }
            else if (role == "Accountant")
            {
                department = "บัญชี";
            }
            else
            {
                department = "หน้าร้าน";
            }
        }

        if (id == 0)
        {
            Staff person = new Staff();
            person.NameTh = nameTh;
            person.Username = username;
            person.Password = password;
            person.Role = role;
            person.Department = department;
            person.Email = "";
            person.Active = true;
            _db.Staff.Add(person);
            _db.SaveChanges();
            return RedirectToAction("Users");
        }

        Staff current = new Staff();
        bool found = false;
        foreach (Staff item in staff)
        {
            if (item.Id == id)
            {
                current = item;
                found = true;
            }
        }
        if (found == false)
        {
            ViewBag.Error = "ไม่พบพนักงาน";
            return View(staff);
        }
        current.NameTh = nameTh;
        current.Username = username;
        if (password != "")
        {
            current.Password = password;
        }
        current.Role = role;
        current.Department = department;
        _db.SaveChanges();
        return RedirectToAction("Users");
    }

    [HttpPost("/Admin/Users/Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult UsersDelete(int id)
    {
        List<Staff> staff = LoadStaff();
        Staff current = new Staff();
        bool found = false;
        int adminCount = 0;
        foreach (Staff item in staff)
        {
            if (item.Role == "Admin")
            {
                adminCount = adminCount + 1;
            }
            if (item.Id == id)
            {
                current = item;
                found = true;
            }
        }
        if (found == false)
        {
            ViewBag.Error = "ไม่พบพนักงาน";
            return View("Users", staff);
        }
        if (current.Role == "Admin" && adminCount <= 1)
        {
            ViewBag.Error = "เหลือแอดมินคนเดียว ลบไม่ได้";
            return View("Users", staff);
        }
        _db.Staff.Remove(current);
        _db.SaveChanges();
        return RedirectToAction("Users");
    }

    private List<Staff> LoadStaff()
    {
        List<Staff> list = _db.Staff.ToList();
        for (int i = 0; i < list.Count; i++)
        {
            for (int j = i + 1; j < list.Count; j++)
            {
                if (list[j].Id < list[i].Id)
                {
                    Staff temp = list[i];
                    list[i] = list[j];
                    list[j] = temp;
                }
            }
        }
        return list;
    }

    private IActionResult ShowMenu(string error)
    {
        return ShowMenu(error, "");
    }

    private IActionResult ShowMenu(string error, string edit)
    {
        if (edit == null)
        {
            edit = "";
        }
        ViewBag.Error = error;
        ViewBag.Edit = edit;
        ViewBag.Buffets = _db.Buffets.ToList();
        return View("Menu", _db.Foods.ToList());
    }

    private IActionResult ShowStore(string error)
    {
        return ShowStore(error, "");
    }

    private IActionResult ShowStore(string error, string edit)
    {
        if (edit == null)
        {
            edit = "";
        }
        ViewBag.Error = error;
        ViewBag.Edit = edit;
        List<Setting> settings = _db.Settings.ToList();
        Setting current = new Setting();
        current.Id = 0;
        current.SitMinutes = 120;
        current.StopOrderAt = 20;
        current.ServiceFee = 0;
        current.Vat = 0;
        current.BossCode = "BOSS";
        foreach (Setting item in settings)
        {
            current = item;
        }
        ViewBag.Setting = current;
        List<Buffet> buffets = _db.Buffets.ToList();
        for (int i = 0; i < buffets.Count; i++)
        {
            for (int j = i + 1; j < buffets.Count; j++)
            {
                if (buffets[j].Price < buffets[i].Price)
                {
                    Buffet temp = buffets[i];
                    buffets[i] = buffets[j];
                    buffets[j] = temp;
                }
            }
        }
        return View("Store", buffets);
    }

    private List<Member> LoadMembers()
    {
        List<Member> list = _db.Members.ToList();
        for (int i = 0; i < list.Count; i++)
        {
            for (int j = i + 1; j < list.Count; j++)
            {
                if (list[j].CreatedOn > list[i].CreatedOn)
                {
                    Member temp = list[i];
                    list[i] = list[j];
                    list[j] = temp;
                }
            }
        }
        return list;
    }
}
