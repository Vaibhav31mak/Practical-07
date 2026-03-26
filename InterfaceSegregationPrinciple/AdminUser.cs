namespace InterfaceSegregationPrinciple;

// As this is abstraction, the summaries for methods specified in respective interfaces.
public class AdminUser : IReadDocument, ICreateDocument, IUpdateDocument, IDeleteDocument
{
    public void CreateDocument(string content)
    {
        Console.WriteLine($"Create Document: {content}");
    }
    public string ReadDocument(int id)
    {
        Console.WriteLine($"Read Document: Id: {id}");
        return "Sample document content.";
    }
    public void UpdateDocument(int id, string content)
    {
        Console.WriteLine($"Update Document: Id: {id}, content: {content}");
    }
    public void DeleteDocument(int id)
    {
        Console.WriteLine($"Delete Document: Id: {id}");
    }
}
