namespace SUSHI_Premium_Yakiniku.ViewModels;

public class RegisterViewModel
{
    public static string[] MonthNames = new string[] { "", "มกราคม", "กุมภาพันธ์", "มีนาคม", "เมษายน", "พฤษภาคม", "มิถุนายน", "กรกฎาคม", "สิงหาคม", "กันยายน", "ตุลาคม", "พฤศจิกายน", "ธันวาคม" };

    public string Code { get; set; } = "";
    public string NameTh { get; set; } = "";
    public string Contact { get; set; } = "";
    public string Gender { get; set; } = "";
    public int BirthMonth { get; set; }
    public string Password { get; set; } = "";
    public string ConfirmPassword { get; set; } = "";
    public bool AcceptedTerms { get; set; }

    public string BirthMonthLabel
    {
        get
        {
            if (BirthMonth >= 1 && BirthMonth <= 12)
            {
                return MonthNames[BirthMonth];
            }
            return "";
        }
    }

    public string AcceptedTermsLabel
    {
        get
        {
            if (AcceptedTerms == true)
            {
                return "ยอมรับ";
            }
            return "ไม่ยอมรับ";
        }
    }
}
