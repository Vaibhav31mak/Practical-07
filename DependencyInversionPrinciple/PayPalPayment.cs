namespace DependencyInversionPrinciple;

public class PayPalPayment : IPayment
{
    /// <summary>
    /// Processes a payment of particular amount in parameters.
    /// Return Type: void.
    /// </summary>
    /// <param name="amount">The amount to be processed.</param>
    public void ProcessPayment(decimal amount)
    {
        Console.WriteLine("Processed PayPal Payment of amount " + amount);
    }
}
