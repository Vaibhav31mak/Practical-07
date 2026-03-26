namespace SingleResponsibilityPrinciple;

// This is the class for printing as its single responsibility
public class InvoicePrinter
{
    /// <summary>
    /// Prints the Invoice with specified amount.
    /// Return Type: void.
    /// </summary>
    /// <param name="invoice">The invoice with the amount to be printed.</param>
    public void Print(Invoice invoice)
    {
        Console.WriteLine($"Amount: {invoice.Amount}");
    }
}
