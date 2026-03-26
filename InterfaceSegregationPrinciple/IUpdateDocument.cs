namespace InterfaceSegregationPrinciple;

public interface IUpdateDocument
{
    /// <summary>
    /// Updates a document of specified id.
    /// Return Type: void.
    /// </summary>
    /// <param name="id">Specifies the id for which document should be updated.</param>
    void UpdateDocument(int id, string content);
}
