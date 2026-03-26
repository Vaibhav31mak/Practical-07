namespace LiskovSubstitutionPrinciple;

public abstract class BankAccount
{
    protected double balance;

    /// <summary>
    /// Specifies the amount to be debited into the account.
    /// Return Type: void.
    /// </summary>
    /// <param name="amount">Specifies the amount to be added to the account.</param>
    public virtual void Deposit(double amount)
    {
        balance += amount;
        Console.WriteLine($"Deposit: {amount}, Total Amount: {balance}");
    }

    /// <summary>
    /// Abstract class Withdraw a particular amount from the account meant to be overriden.
    /// Return Type: void.
    /// </summary>
    /// <param name="amount">Amount to be deducted from balance.</param>
    public abstract void Withdraw(double amount);
    /// <summary>
    /// Returns the balance in the account.
    /// Return Type: double.
    /// </summary>
    public double GetBalance()
    {
        return balance;
    }
}
