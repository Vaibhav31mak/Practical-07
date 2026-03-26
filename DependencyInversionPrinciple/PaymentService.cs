namespace DependencyInversionPrinciple;

// This is payment service for the payment.
public class PaymentService
{
    private readonly IPayment _paymentProcessor;
    public PaymentService(IPayment paymentProcessor)
    {
        _paymentProcessor = paymentProcessor;
    }
    /// <summary>
    /// Processes a payment of specified amount.
    /// Return Type: void.
    /// </summary>
    /// <param name="amount">The amount to be processed.</param>
    public void ExecutePayment(decimal amount)
    {
        _paymentProcessor.ProcessPayment(amount);
    }
}
