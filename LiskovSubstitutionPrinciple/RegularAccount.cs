namespace LiskovSubstitutionPrinciple;

public class RegularAccount : BankAccount
{
    /// <summary>
    /// Withdraw the specified amount from the account balance.
    /// Return Type: void.
    /// </summary>
    /// <param name="amount">Specifies the amout to withdraw. If Insufficient balance, then prints respective message for it.</param>
    public override void Withdraw(double amount)
    {
        if (balance >= amount)
        {
            balance -= amount;
            Console.WriteLine($"Withdraw: {amount}, Balance: {balance}");
        }
        else
        {
            Console.WriteLine($"Trying to Withdraw: {amount}, Less Balance, Available balance: {balance}");
        }
    }
}
