namespace InterfaceSegregationPrinciple;

// If for this user I had an interface that had all methods like update, delete and create then
// it would have violated ISP and would have given 'InterfaceMethodNotImplemented' Exception.
public class ReadOnlyUser : IReadDocument
{
    public string ReadDocument(int id)
    {
        return $"Sample Document Content for id: {id}";
    }
}
