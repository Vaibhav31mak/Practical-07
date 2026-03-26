using DependencyInversionPrinciple;

// One can just use service to use any payment method and follow OCP and DIP as well here.

IPayment creditCardPayment = new CreditCardPayment();
PaymentService paymentService = new PaymentService(creditCardPayment);
paymentService.ExecutePayment(100.50m);

IPayment paypalPayment = new PayPalPayment();
paymentService = new PaymentService(paypalPayment);
paymentService.ExecutePayment(150.75m);

Console.ReadKey();