namespace LiskovSubstitutionPrinciple;

public class FixedTermDepositAccount : BankAccount
{
    // termEnded as boolean property to check the term of FD for SIMPLICITY only.
    // Readonly property to it as its readable property only.
    private readonly bool termEnded = false;
    /// <summary>
    /// Withdraw the specified amount from the account balance.
    /// </summary>
    /// <param name="amount">The amount to be deducted from the balance only if term has been ended.</param>
    public override void Withdraw(double amount)
    {
        if (!termEnded)
        {
            Console.WriteLine("Cannot withdraw from a fixed term deposit account until term ends");
        }
        else if (balance >= amount)
        {
            balance -= amount;
            Console.WriteLine($"Withdraw: {amount}, Balance: {balance}");
        }
        else
        {
            Console.WriteLine($"Trying to Withdraw: {amount}, Insufficient Funds, Available Funds: {balance}");
        }
    }
}
