using InterfaceSegregationPrinciple;

// I have separated interfaces for CRUD on document so that I wouldn't get Interface method 
// not implemented exception.
AdminUser adminUser = new AdminUser();
adminUser.CreateDocument("Text Document");
adminUser.ReadDocument(1);
adminUser.UpdateDocument(1, "Updating the Content");
adminUser.DeleteDocument(1);
ReadOnlyUser readOnlyUser = new ReadOnlyUser();
readOnlyUser.ReadDocument(1);
//readOnlyUser.CreateDocument(); //Compile Time Error because method doesn't exist

Console.ReadLine();