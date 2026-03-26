namespace InterfaceSegregationPrinciple;

public interface ICreateDocument
{
    /// <summary>
    /// Create a document of specified content.
    /// Return Type: void.
    /// </summary>
    /// <param name="content">Content for which the document should created.</param>
    void CreateDocument(string content);
}
