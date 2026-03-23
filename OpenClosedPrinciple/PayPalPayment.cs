namespace OpenClosedPrinciple;

public class PayPalPayment : IPayment
{
    public void ProcessPayment(decimal amount)
    {
        Console.WriteLine("Processed PayPal Payment of amount " + amount);
    }
}
