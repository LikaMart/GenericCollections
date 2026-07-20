using GenericCollections.Models.Enums;

namespace GenericCollections.Models;

public class Car : BaseModel
{
    public required string Name { get; set; }
    public string? Description { get; set; }
    public DateTime ReleaseDate { get; set; }
    public TransmisionTypeEnum TransmisionType { get; set; }
    public decimal Price { get; set; }
    public int CarInReserveQuantity { get; set; }

    public override string ToString()
    {
        return $"Id:{Id}; Name:{Name}; Description: {Description}; ReleaseDate: {ReleaseDate}; TransmisionType: {TransmisionType}; Price: {Price}; CarInReserveQuantity: {CarInReserveQuantity}";
    }
}
