using GenericCollections.Models.Enums;

namespace GenericCollections.Models;

public class CarRentHistory : BaseModel
{
    public DateTime RentDate { get; set; }
    public DateTime? EndDate { get; set; }
    public Guid UserId { get; set; }
    public Guid CarId { get; set; }
    public int Duration { get; set; }
    public decimal TotalCost { get; set; }
    public CarRentStatusEnum RentStatus { get; set; } = CarRentStatusEnum.InProgress;

    public override string ToString()
    {
        return $"Id:{Id}; RentDate: {RentDate}; EndDate: {EndDate}; UserId: {UserId}; CarId: {CarId}; Duration: {Duration}; TotalCost: {TotalCost}; RentStatus: {RentStatus}";
    }
}
