namespace InterfaceSegregationPrinciple;

public interface IReadDocument
{
    /// <summary>
    /// Read a document of specified id.
    /// Return Type: void.
    /// </summary>
    /// <param name="id">Specifies the id for which document should be Read.</param>
    string ReadDocument(int id);
}
