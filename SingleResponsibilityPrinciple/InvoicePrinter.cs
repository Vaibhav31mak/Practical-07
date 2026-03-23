namespace SingleResponsibilityPrinciple;

// This is the class for printing as its single responsibility
public class InvoicePrinter
{
    // Print - Method prints invoice calculation
    // Return Type - Void
    public void Print(Invoice invoice)
    {
        Console.WriteLine($"Amount: {invoice.Amount}");
    }
}
