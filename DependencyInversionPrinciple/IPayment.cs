namespace DependencyInversionPrinciple;
// Interface for processing payment
// This will follow OCP as if one needs to add another payment method, let's say the BankTransfer
// payment method, then one can just extend and add another class implementing this interface for
// BankTransfer Payment method wothout modifying anything and the Open/Closed Principle is followed.
public interface IPayment
{
    // This method is for processing payment
    void ProcessPayment(decimal amount);
}

// Infact by following OCP we suprisingly without doing anything also follow DIP, LSP and ISP here.