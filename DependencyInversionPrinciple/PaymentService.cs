namespace DependencyInversionPrinciple;

// This is payment service for the payment.
public class PaymentService
{
    private readonly IPayment _paymentProcessor;
    public PaymentService(IPayment paymentProcessor)
    {
        _paymentProcessor = paymentProcessor;
    }
    public void ExecutePayment(decimal amount)
    {
        _paymentProcessor.ProcessPayment(amount);
    }
}
