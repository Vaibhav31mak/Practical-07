namespace DependencyInversionPrinciple;

// Implemented the Payment interface as Credit Card Payment
public class CreditCardPayment : IPayment
{
    public void ProcessPayment(decimal amount)
    {
        Console.WriteLine("Processed Credit Card Payment of amount " + amount);
    }
}
