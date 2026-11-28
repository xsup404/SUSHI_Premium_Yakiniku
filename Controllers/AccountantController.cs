using CSI402.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SUSHI_Premium_Yakiniku.Controllers;

[Authorize(Roles = "Accountant")]
public class AccountantController : Controller
{
    private readonly Csi402dbContext _db;

    public AccountantController(Csi402dbContext db)
    {
        _db = db;
    }

    [HttpGet("/Accountant/Dashboard")]
    public IActionResult Dashboard(string from, string to)
    {
        DateTime[] range = Range(from, to);
        AccountBooks books = Build(range[0], range[1]);
        return View(books);
    }

    [HttpGet("/Accountant/Export")]
    public IActionResult Export(string from, string to, string kind)
    {
        DateTime[] range = Range(from, to);
        AccountBooks books = Build(range[0], range[1]);
        if (kind == null)
        {
            kind = "";
        }

        string body = "";
        string name = "";
        if (kind == "days")
        {
            body = DaysCsv(books);
            name = "sales-days-" + Stamp(range[0]) + "-" + Stamp(range[1]) + ".csv";
        }
        else if (kind == "months")
        {
            body = MonthsCsv(books);
            name = "sales-months-" + YearMonth(range[0]) + "-" + YearMonth(range[1]) + ".csv";
        }
        else
        {
            body = BillsCsv(books);
            name = "sales-bills-" + Stamp(range[0]) + "-" + Stamp(range[1]) + ".csv";
        }

        Response.Headers.Append("Content-Disposition", "attachment; filename=" + name);
        return Content("\uFEFF" + body, "text/csv; charset=utf-8");
    }

    private AccountBooks Build(DateTime start, DateTime end)
    {
        List<Bill> allBills = _db.Bills.ToList();
        List<Pay> pays = _db.Pays.ToList();

        List<Bill> chosen = new List<Bill>();
        DateTime until = end.Date.AddDays(1);
        foreach (Bill bill in allBills)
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

        List<PeriodMoney> days = new List<PeriodMoney>();
        DateTime cursor = start.Date;
        while (cursor <= end.Date)
        {
            PeriodMoney row = new PeriodMoney();
            row.Start = cursor;
            row.Label = cursor.ToString("dd/MM/yyyy");
            days.Add(row);
            cursor = cursor.AddDays(1);
        }

        List<PeriodMoney> months = new List<PeriodMoney>();
        DateTime monthCursor = new DateTime(start.Year, start.Month, 1);
        DateTime lastMonth = new DateTime(end.Year, end.Month, 1);
        while (monthCursor <= lastMonth)
        {
            PeriodMoney row = new PeriodMoney();
            row.Start = monthCursor;
            row.Label = monthCursor.ToString("MM/yyyy");
            months.Add(row);
            monthCursor = monthCursor.AddMonths(1);
        }

        AccountBooks books = new AccountBooks();
        books.From = start.Date;
        books.To = end.Date;
        books.Days = days;
        books.Months = months;
        books.Lines = new List<BillLine>();
        books.Cancelled = new List<BillLine>();

        List<Guid> cashBills = new List<Guid>();
        List<Guid> promptBills = new List<Guid>();
        List<Guid> cardBills = new List<Guid>();
        List<Guid> transferBills = new List<Guid>();

        foreach (Bill bill in chosen)
        {
            BillLine line = MakeLine(bill, pays);
            books.Lines.Add(line);

            PeriodMoney day = FindPeriod(days, bill.ClosedOn.Date);
            if (bill.IsCancel == true)
            {
                books.CancelCount = books.CancelCount + 1;
                books.CancelAmount = books.CancelAmount + bill.Total;
                books.Cancelled.Add(line);
                if (day.Start == bill.ClosedOn.Date)
                {
                    day.CancelCount = day.CancelCount + 1;
                    day.CancelAmount = day.CancelAmount + bill.Total;
                }
            }
            else
            {
                books.NetCount = books.NetCount + 1;
                books.Net = books.Net + bill.Total;
                if (day.Start == bill.ClosedOn.Date)
                {
                    day.NetCount = day.NetCount + 1;
                    day.Net = day.Net + bill.Total;
                }
                if (bill.BillType == "Buffet")
                {
                    books.BuffetCount = books.BuffetCount + 1;
                    books.BuffetNet = books.BuffetNet + bill.Total;
                    if (day.Start == bill.ClosedOn.Date)
                    {
                        day.Buffet = day.Buffet + bill.Total;
                    }
                }
                else
                {
                    books.AlaCount = books.AlaCount + 1;
                    books.AlaNet = books.AlaNet + bill.Total;
                    if (day.Start == bill.ClosedOn.Date)
                    {
                        day.Ala = day.Ala + bill.Total;
                    }
                }

                foreach (Pay pay in pays)
                {
                    if (pay.OpenId == bill.OpenId)
                    {
                        AddChannel(books, day, pay, cashBills, promptBills, cardBills, transferBills);
                    }
                }
            }
        }

        books.CashCount = cashBills.Count;
        books.PromptCount = promptBills.Count;
        books.CardCount = cardBills.Count;
        books.TransferCount = transferBills.Count;
        books.PaySum = books.Cash + books.Prompt + books.Card + books.Transfer;
        books.PayGap = books.PaySum - books.Net;
        if (books.NetCount == 0)
        {
            books.Average = 0;
        }
        else
        {
            books.Average = Math.Round(books.Net / books.NetCount, 2);
        }

        foreach (PeriodMoney day in days)
        {
            if (day.NetCount == 0)
            {
                day.Average = 0;
            }
            else
            {
                day.Average = Math.Round(day.Net / day.NetCount, 2);
            }
            if (day.Net > books.Peak)
            {
                books.Peak = day.Net;
                books.BestDay = day.Start;
                books.BestAmount = day.Net;
            }
            PeriodMoney month = FindPeriod(months, new DateTime(day.Start.Year, day.Start.Month, 1));
            if (month.Start.Year == day.Start.Year && month.Start.Month == day.Start.Month)
            {
                month.NetCount = month.NetCount + day.NetCount;
                month.Net = month.Net + day.Net;
                month.CancelCount = month.CancelCount + day.CancelCount;
                month.CancelAmount = month.CancelAmount + day.CancelAmount;
                month.Cash = month.Cash + day.Cash;
                month.Prompt = month.Prompt + day.Prompt;
                month.Card = month.Card + day.Card;
                month.Transfer = month.Transfer + day.Transfer;
                month.Buffet = month.Buffet + day.Buffet;
                month.Ala = month.Ala + day.Ala;
            }
        }
        foreach (PeriodMoney month in months)
        {
            if (month.NetCount == 0)
            {
                month.Average = 0;
            }
            else
            {
                month.Average = Math.Round(month.Net / month.NetCount, 2);
            }
        }
        if (books.Peak == 0)
        {
            books.BestDay = null;
            books.BestAmount = 0;
        }
        return books;
    }

    private void AddChannel(AccountBooks books, PeriodMoney day, Pay pay, List<Guid> cashBills, List<Guid> promptBills, List<Guid> cardBills, List<Guid> transferBills)
    {
        if (pay.Method == "Cash")
        {
            books.Cash = books.Cash + pay.Amount;
            day.Cash = day.Cash + pay.Amount;
            Remember(cashBills, pay.OpenId);
        }
        else if (pay.Method == "PromptPay")
        {
            books.Prompt = books.Prompt + pay.Amount;
            day.Prompt = day.Prompt + pay.Amount;
            Remember(promptBills, pay.OpenId);
        }
        else if (pay.Method == "CreditCard")
        {
            books.Card = books.Card + pay.Amount;
            day.Card = day.Card + pay.Amount;
            Remember(cardBills, pay.OpenId);
        }
        else if (pay.Method == "Transfer")
        {
            books.Transfer = books.Transfer + pay.Amount;
            day.Transfer = day.Transfer + pay.Amount;
            Remember(transferBills, pay.OpenId);
        }
    }

    private void Remember(List<Guid> ids, Guid id)
    {
        foreach (Guid item in ids)
        {
            if (item == id)
            {
                return;
            }
        }
        ids.Add(id);
    }

    private PeriodMoney FindPeriod(List<PeriodMoney> rows, DateTime start)
    {
        foreach (PeriodMoney row in rows)
        {
            if (row.Start == start)
            {
                return row;
            }
        }
        PeriodMoney blank = new PeriodMoney();
        blank.Start = DateTime.MinValue;
        return blank;
    }

    private BillLine MakeLine(Bill bill, List<Pay> pays)
    {
        BillLine line = new BillLine();
        line.OpenId = bill.OpenId;
        line.TableId = bill.TableId;
        line.Kind = "อาลาคาร์ต";
        if (bill.BillType == "Buffet")
        {
            line.Kind = "บุฟเฟต์";
        }
        line.Adults = bill.Adults;
        line.Children = bill.Children;
        line.Total = bill.Total;
        line.IsCancel = bill.IsCancel;
        line.Status = "ปกติ";
        if (bill.IsCancel == true)
        {
            line.Status = "ยกเลิก";
        }
        line.ClosedOn = bill.ClosedOn;
        line.CancelOn = bill.CancelOn;
        if (bill.CancelWhy == null)
        {
            line.CancelWhy = "";
        }
        else
        {
            line.CancelWhy = bill.CancelWhy;
        }
        if (bill.CancelBy == null)
        {
            line.CancelBy = "";
        }
        else
        {
            line.CancelBy = bill.CancelBy;
        }
        if (bill.TaxName == null)
        {
            line.Note = "";
        }
        else
        {
            line.Note = bill.TaxName;
        }

        string screen = "";
        string csv = "";
        foreach (Pay pay in pays)
        {
            if (pay.OpenId == bill.OpenId)
            {
                string screenBit = MethodName(pay.Method) + " " + pay.Amount.ToString("N2");
                string csvBit = MethodName(pay.Method) + " " + Money(pay.Amount);
                if (screen == "")
                {
                    screen = screenBit;
                    csv = csvBit;
                }
                else
                {
                    screen = screen + " / " + screenBit;
                    csv = csv + " / " + csvBit;
                }
            }
        }
        line.PayText = screen;
        line.PayTextCsv = csv;
        return line;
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

    private string BillsCsv(AccountBooks books)
    {
        string text = "";
        text = text + Row(new string[] { "เลขที่บิล", "วันที่ปิด", "เวลาปิด", "โต๊ะ", "แบบ", "ผู้ใหญ่", "เด็ก", "วิธีจ่าย", "ยอด", "สถานะ", "เหตุผลยกเลิก", "ผู้ยกเลิก", "เวลายกเลิก", "หมายเหตุ/ส่วนลด" }) + "\r\n";
        foreach (BillLine line in books.Lines)
        {
            string cancelOn = "";
            if (line.CancelOn != null)
            {
                cancelOn = Iso(line.CancelOn.Value) + " " + Clock(line.CancelOn.Value);
            }
            text = text + Row(new string[]
            {
                line.OpenId.ToString(),
                Iso(line.ClosedOn),
                Clock(line.ClosedOn),
                line.TableId.ToString(),
                line.Kind,
                line.Adults.ToString(),
                line.Children.ToString(),
                line.PayTextCsv,
                Money(line.Total),
                line.Status,
                line.CancelWhy,
                line.CancelBy,
                cancelOn,
                line.Note
            }) + "\r\n";
        }
        return text;
    }

    private string DaysCsv(AccountBooks books)
    {
        string text = "";
        text = text + SummaryHead() + "\r\n";
        foreach (PeriodMoney row in books.Days)
        {
            text = text + SummaryRow(Iso(row.Start), row) + "\r\n";
        }
        return text;
    }

    private string MonthsCsv(AccountBooks books)
    {
        string text = "";
        text = text + SummaryHead() + "\r\n";
        foreach (PeriodMoney row in books.Months)
        {
            text = text + SummaryRow(row.Start.Year.ToString() + "-" + Two(row.Start.Month), row) + "\r\n";
        }
        return text;
    }

    private string SummaryHead()
    {
        return Row(new string[] { "ช่วง", "จำนวนบิลสุทธิ", "ยอดขายสุทธิ", "ยอดเฉลี่ย", "จำนวนยกเลิก", "ยอดยกเลิก", "เงินสด", "พร้อมเพย์", "บัตร", "โอน", "บุฟเฟต์", "อาลาคาร์ต" });
    }

    private string SummaryRow(string label, PeriodMoney row)
    {
        return Row(new string[]
        {
            label,
            row.NetCount.ToString(),
            Money(row.Net),
            Money(row.Average),
            row.CancelCount.ToString(),
            Money(row.CancelAmount),
            Money(row.Cash),
            Money(row.Prompt),
            Money(row.Card),
            Money(row.Transfer),
            Money(row.Buffet),
            Money(row.Ala)
        });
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

    private string YearMonth(DateTime day)
    {
        return day.Year.ToString() + Two(day.Month);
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

    private DateTime[] Range(string from, string to)
    {
        DateTime start = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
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

    private string Row(string[] cells)
    {
        string line = "";
        for (int i = 0; i < cells.Length; i++)
        {
            if (i > 0)
            {
                line = line + ",";
            }
            line = line + Cell(cells[i]);
        }
        return line;
    }

    private string Cell(string value)
    {
        if (value == null)
        {
            value = "";
        }
        string safe = value.Replace("\"", "\"\"");
        bool quote = false;
        if (safe.Contains(",") == true || safe.Contains("\"") == true || safe.Contains("\n") == true || safe.Contains("\r") == true)
        {
            quote = true;
        }
        if (quote == true)
        {
            return "\"" + safe + "\"";
        }
        return safe;
    }

}

public class AccountBooks
{
    public DateTime From { get; set; }

    public DateTime To { get; set; }

    public decimal Net { get; set; }

    public int NetCount { get; set; }

    public decimal Average { get; set; }

    public int CancelCount { get; set; }

    public decimal CancelAmount { get; set; }

    public decimal Cash { get; set; }

    public int CashCount { get; set; }

    public decimal Prompt { get; set; }

    public int PromptCount { get; set; }

    public decimal Card { get; set; }

    public int CardCount { get; set; }

    public decimal Transfer { get; set; }

    public int TransferCount { get; set; }

    public decimal PaySum { get; set; }

    public decimal PayGap { get; set; }

    public decimal BuffetNet { get; set; }

    public int BuffetCount { get; set; }

    public decimal AlaNet { get; set; }

    public int AlaCount { get; set; }

    public DateTime? BestDay { get; set; }

    public decimal BestAmount { get; set; }

    public decimal Peak { get; set; }

    public List<PeriodMoney> Days { get; set; } = new List<PeriodMoney>();

    public List<PeriodMoney> Months { get; set; } = new List<PeriodMoney>();

    public List<BillLine> Lines { get; set; } = new List<BillLine>();

    public List<BillLine> Cancelled { get; set; } = new List<BillLine>();
}

public class PeriodMoney
{
    public DateTime Start { get; set; }

    public string Label { get; set; } = "";

    public int NetCount { get; set; }

    public decimal Net { get; set; }

    public decimal Average { get; set; }

    public int CancelCount { get; set; }

    public decimal CancelAmount { get; set; }

    public decimal Cash { get; set; }

    public decimal Prompt { get; set; }

    public decimal Card { get; set; }

    public decimal Transfer { get; set; }

    public decimal Buffet { get; set; }

    public decimal Ala { get; set; }
}

public class BillLine
{
    public Guid OpenId { get; set; }

    public int TableId { get; set; }

    public string Kind { get; set; } = "";

    public int Adults { get; set; }

    public int Children { get; set; }

    public string PayText { get; set; } = "";

    public string PayTextCsv { get; set; } = "";

    public decimal Total { get; set; }

    public string Status { get; set; } = "";

    public bool IsCancel { get; set; }

    public string CancelWhy { get; set; } = "";

    public string CancelBy { get; set; } = "";

    public DateTime ClosedOn { get; set; }

    public DateTime? CancelOn { get; set; }

    public string Note { get; set; } = "";
}
