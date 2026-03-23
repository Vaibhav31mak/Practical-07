namespace SingleResponsibilityPrinciple;

// The class has Single Responsibility of Invoice
public class Invoice
{
    public decimal Amount { get; init; }
    public Invoice(decimal amount)
    {
        this.Amount = amount;
    }
    public decimal CalculateTax()
    {
        // CalculateTax() - Tax for Invoice
        // Return Type - Decimal
        return Amount * 0.18m;
    }
}