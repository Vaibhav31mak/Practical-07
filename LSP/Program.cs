using LSP;

Console.WriteLine("RegularAccount:");
BankAccount RegularBankAccount = new RegularAccount();
RegularBankAccount.Deposit(1000);
RegularBankAccount.Deposit(500);
RegularBankAccount.Withdraw(900);
RegularBankAccount.Withdraw(800);
Console.WriteLine("FixedTermDepositAccount:");
BankAccount FixedTermDepositBankAccount = new FixedTermDepositAccount();
FixedTermDepositBankAccount.Deposit(1000);
FixedTermDepositBankAccount.Withdraw(500);

Console.ReadLine();