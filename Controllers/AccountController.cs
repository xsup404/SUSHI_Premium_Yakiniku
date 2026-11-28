using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CSI402.Model;
using SUSHI_Premium_Yakiniku.ViewModels;

namespace SUSHI_Premium_Yakiniku.Controllers;

public class AccountController : Controller
{
    private readonly Csi402dbContext _db;

    public AccountController(Csi402dbContext db)
    {
        _db = db;
    }

    [AllowAnonymous]
    [HttpGet("/Account/Login")]
    public IActionResult Login(string returnUrl)
    {
        LoginViewModel model = new LoginViewModel();
        if (returnUrl == null)
        {
            model.ReturnUrl = "";
        }
        else
        {
            model.ReturnUrl = returnUrl;
        }
        return View(model);
    }

    [AllowAnonymous]
    [HttpPost("/Account/Login")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        string username = model.Username;
        if (username == null)
        {
            username = "";
        }
        username = username.Trim();
        model.Username = username;

        string password = model.Password;
        if (password == null)
        {
            password = "";
        }
        model.Password = password;

        if (password == "1234")
        {
            if (username == "staff")
            {
                await SignInAsync("2", "คุณอาทิตย์ ใจดี", "Staff", "");
                return GoAfterLogin("Staff");
            }
            if (username == "cashier")
            {
                await SignInAsync("3", "คุณปิยะดา เงินสด", "Cashier", "");
                return GoAfterLogin("Cashier");
            }
            if (username == "kitchen")
            {
                await SignInAsync("4", "เชฟเคนจิ วาตานาเบะ", "Kitchen", "");
                return GoAfterLogin("Kitchen");
            }
            if (username == "manager")
            {
                await SignInAsync("1", "คุณมานี ศรีสุข", "Manager", "");
                return GoAfterLogin("Manager");
            }
            if (username == "admin")
            {
                await SignInAsync("5", "คุณอรทัย ระบบ", "Admin", "");
                return GoAfterLogin("Admin");
            }
            if (username == "accountant")
            {
                await SignInAsync("6", "คุณศศิธร บัญชี", "Accountant", "");
                return GoAfterLogin("Accountant");
            }
        }

        List<Staff> staffList = _db.Staff.ToList();
        foreach (Staff item in staffList)
        {
            if (item.Username == username)
            {
                if (item.Active == false)
                {
                    ViewBag.Error = "บัญชีนี้ถูกปิด";
                    return View(model);
                }
                if (item.Password != password)
                {
                    ViewBag.Error = "รหัสผ่านไม่ถูกต้อง";
                    return View(model);
                }
                await SignInAsync(item.Id.ToString(), item.NameTh, item.Role, "");
                return GoAfterLogin(item.Role);
            }
        }

        List<Member> members = _db.Members.ToList();
        Member member = new Member();
        bool found = false;
        foreach (Member item in members)
        {
            if (item.Contact == username || item.Code == username)
            {
                member = item;
                found = true;
            }
        }

        if (found == false)
        {
            ViewBag.Error = "ไม่พบบัญชีนี้ — สมัครสมาชิกแล้วเข้าสู่ระบบใหม่";
            return View(model);
        }
        if (member.Password != password)
        {
            ViewBag.Error = "รหัสผ่านไม่ถูกต้อง";
            return View(model);
        }

        await SignInAsync(member.Code, member.NameTh, "Customer", member.Code);
        return RedirectToAction("Index", "Home");
    }

    [AllowAnonymous]
    [HttpGet("/Account/Register")]
    public IActionResult Register()
    {
        string registered = "";
        if (TempData["Registered"] != null)
        {
            registered = TempData["Registered"].ToString();
        }
        if (registered == "1")
        {
            ViewBag.Registered = true;
        }
        else
        {
            ViewBag.Registered = false;
        }
        return View(new RegisterViewModel());
    }

    [AllowAnonymous]
    [HttpPost("/Account/Register")]
    [ValidateAntiForgeryToken]
    public IActionResult Register(RegisterViewModel model)
    {
        string nameTh = model.NameTh;
        if (nameTh == null)
        {
            nameTh = "";
        }
        nameTh = nameTh.Trim();

        string contact = model.Contact;
        if (contact == null)
        {
            contact = "";
        }
        contact = contact.Trim();

        string gender = model.Gender;
        if (gender == null)
        {
            gender = "";
        }
        gender = gender.Trim();

        string password = model.Password;
        if (password == null)
        {
            password = "";
        }

        string confirmPassword = model.ConfirmPassword;
        if (confirmPassword == null)
        {
            confirmPassword = "";
        }

        if (nameTh == "" || nameTh.Length < 2)
        {
            ViewBag.Error = "กรอกชื่อที่ใช้เรียก";
            return View(model);
        }
        if (nameTh.Length > 120)
        {
            ViewBag.Error = "ชื่อยาวเกิน 120 ตัวอักษร";
            return View(model);
        }
        if (contact == "" || contact.Length < 3)
        {
            ViewBag.Error = "กรอกโทรหรืออีเมล";
            return View(model);
        }
        if (contact.Length > 120)
        {
            ViewBag.Error = "โทรหรืออีเมลยาวเกิน 120 ตัวอักษร";
            return View(model);
        }
        if (model.BirthMonth < 1 || model.BirthMonth > 12)
        {
            ViewBag.Error = "เลือกเดือนเกิด";
            return View(model);
        }
        if (gender != "ชาย" && gender != "หญิง" && gender != "ไม่ระบุ")
        {
            ViewBag.Error = "เลือกเพศ";
            return View(model);
        }
        if (model.AcceptedTerms == false)
        {
            ViewBag.Error = "ต้องยอมรับเงื่อนไขก่อนสมัคร";
            return View(model);
        }
        if (password.Length < 4)
        {
            ViewBag.Error = "รหัสผ่านอย่างน้อย 4 ตัว";
            return View(model);
        }
        if (password != confirmPassword)
        {
            ViewBag.Error = "รหัสผ่านกับยืนยันไม่ตรงกัน";
            return View(model);
        }

        List<Member> members = _db.Members.ToList();
        bool found = false;
        foreach (Member m in members)
        {
            if (m.Contact == contact)
            {
                found = true;
                break;
            }
        }
        if (found == true)
        {
            ViewBag.Error = "โทรหรืออีเมลนี้สมัครแล้ว — เข้าสู่ระบบได้";
            return View(model);
        }

        int nextNumber = 9000;
        foreach (Member m in members)
        {
            if (m.Code.StartsWith("C-"))
            {
                string numText = m.Code.Substring(2);
                int number = 0;
                bool ok = int.TryParse(numText, out number);
                if (ok == true)
                {
                    if (number >= nextNumber)
                    {
                        nextNumber = number + 1;
                    }
                }
            }
        }

        Member newMember = new Member();
        newMember.Code = "C-" + nextNumber;
        newMember.NameTh = nameTh;
        newMember.Contact = contact;
        newMember.Gender = gender;
        newMember.BirthMonth = Convert.ToSByte(model.BirthMonth);
        newMember.Password = password;
        newMember.Agree = true;

        _db.Members.Add(newMember);
        _db.SaveChanges();

        TempData["Registered"] = "1";
        return RedirectToAction("Register");
    }

    [Authorize(Roles = "Customer")]
    [HttpGet("/Account/Member")]
    public IActionResult Member()
    {
        string code = "";
        if (User.FindFirst("member_code") != null)
        {
            code = User.FindFirst("member_code").Value;
        }
        if (code == "" && User.FindFirst(ClaimTypes.NameIdentifier) != null)
        {
            code = User.FindFirst(ClaimTypes.NameIdentifier).Value;
        }

        List<Member> members = _db.Members.ToList();
        foreach (Member member in members)
        {
            if (member.Code == code)
            {
                return View(ToForm(member));
            }
        }
        return RedirectToAction("Login");
    }

    [AllowAnonymous]
    [HttpGet("/Account/Logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    [AllowAnonymous]
    [HttpGet("/Account/Denied")]
    public IActionResult Denied()
    {
        return View();
    }

    private RegisterViewModel ToForm(Member member)
    {
        RegisterViewModel form = new RegisterViewModel();
        form.Code = member.Code;
        form.NameTh = member.NameTh;
        form.Contact = member.Contact;
        form.BirthMonth = member.BirthMonth;
        form.AcceptedTerms = member.Agree;
        if (member.Gender == "???" || member.Gender == "ชาย")
        {
            form.Gender = "ชาย";
        }
        else if (member.Gender == "????" || member.Gender == "หญิง")
        {
            form.Gender = "หญิง";
        }
        else if (member.Gender == "???????" || member.Gender == "ไม่ระบุ")
        {
            form.Gender = "ไม่ระบุ";
        }
        else
        {
            form.Gender = member.Gender;
        }
        return form;
    }

    private async Task SignInAsync(string id, string nameTh, string role, string memberCode)
    {
        List<Claim> claims = new List<Claim>();
        claims.Add(new Claim(ClaimTypes.NameIdentifier, id));
        claims.Add(new Claim(ClaimTypes.Name, nameTh));
        claims.Add(new Claim(ClaimTypes.Role, role));
        if (memberCode != "")
        {
            claims.Add(new Claim("member_code", memberCode));
        }

        ClaimsIdentity identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
    }

    private IActionResult GoAfterLogin(string role)
    {
        if (role == "Staff")
        {
            return RedirectToAction("Tables", "Staff");
        }
        if (role == "Cashier")
        {
            return RedirectToAction("Checkout", "Cashier");
        }
        if (role == "Kitchen")
        {
            return RedirectToAction("KDS", "Kitchen");
        }
        if (role == "Manager")
        {
            return RedirectToAction("Dashboard", "Manager");
        }
        if (role == "Admin")
        {
            return RedirectToAction("Menu", "Admin");
        }
        if (role == "Accountant")
        {
            return RedirectToAction("Dashboard", "Accountant");
        }
        return RedirectToAction("Index", "Home");
    }
}
