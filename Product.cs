namespace POSApp;

public class Product
{
    public string Code { get; set; }
    public string Name { get; set; }
    public string Unit { get; set; }
    public decimal UnitPrice { get; set; }

    public Product(string code, string name, string unit, decimal unitPrice)
    {
        Code = code;
        Name = name;
        Unit = unit;
        UnitPrice = unitPrice;
    }

    public override string ToString() => $"{Code} - {Name}";
}
