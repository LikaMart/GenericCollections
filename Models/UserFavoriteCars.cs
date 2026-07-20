namespace GenericCollections.Models;

public class UserFavoriteCars : BaseModel
{
    public Guid UserId { get; set; }

    public  Guid CarId { get; set; }

    public string? Note { get; set; }

    public override string ToString()
    {
        return $"Id:{Id}; UserId: {UserId}; CarId: {CarId}; Note: {Note}";
    }
}
