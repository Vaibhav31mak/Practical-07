namespace InterfaceSegregationPrinciple;

public interface IDeleteDocument
{
    /// <summary>
    /// Delete a document of specified id.
    /// Return Type: void.
    /// </summary>
    /// <param name="id">Specifies the id for which document should be deleted.</param>
    void DeleteDocument(int id);
}
