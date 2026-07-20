namespace GenericCollections.Models;

public abstract class BaseModel
{
    public Guid Id { get; set; } = Guid.NewGuid(); // unique identifier for each model
}
