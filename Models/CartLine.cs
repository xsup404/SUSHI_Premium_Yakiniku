namespace CSI402.Model;

public class CartLine
{
    public int FoodId { get; set; }
    public string NameTh { get; set; }
    public int Quantity { get; set; }

    public CartLine()
    {
        NameTh = "";
    }
}
