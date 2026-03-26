namespace SingleResponsibilityPrinciple;

// The class has Single Responsibility of Invoice
public class Invoice
{
    public decimal Amount { get; init; }
    public Invoice(decimal amount)
    {
        this.Amount = amount;
    }
    /// <summary>
    /// Calculates tax by adding 18% GST.
    /// Return Type: void.
    /// </summary>
    public decimal CalculateTax()
    {
        return Amount * 0.18m;
    }
}