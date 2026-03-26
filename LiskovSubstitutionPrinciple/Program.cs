using LiskovSubstitutionPrinciple;

// Using the regular account through polymorphism
Console.WriteLine("RegularAccount:");
BankAccount RegularBankAccount = new RegularAccount();
RegularBankAccount.Deposit(1000);
RegularBankAccount.Deposit(500);
RegularBankAccount.Withdraw(900);
RegularBankAccount.Withdraw(800);

// Using the FD account through polymorphism
Console.WriteLine("FixedTermDepositAccount:");
BankAccount FixedTermDepositBankAccount = new FixedTermDepositAccount();
FixedTermDepositBankAccount.Deposit(1000);
FixedTermDepositBankAccount.Withdraw(500);

Console.ReadLine();     