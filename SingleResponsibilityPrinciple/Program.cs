using SingleResponsibilityPrinciple;

Invoice invoice = new Invoice(40m);
Console.WriteLine(invoice.CalculateTax());

// Simplified new expression by using new() instead of new InvoicePrinter for modern C#
InvoicePrinter invoicePrinter = new();
invoicePrinter.Print(invoice);

Console.ReadKey();