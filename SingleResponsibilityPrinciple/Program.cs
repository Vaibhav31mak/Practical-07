using SingleResponsibilityPrinciple;

Invoice invoice = new Invoice(40m);
InvoicePrinter invoicePrinter = new InvoicePrinter();
invoicePrinter.Print(invoice);
Console.ReadKey();