using GenericCollections.Models.Enums;

namespace GenericCollections.Models;

public class User : BaseModel
{
    public required string UserName { get; set; }
    public required string Password { get; set; }
    public required string Email { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public UserTypeEnum UserType { get; set; } = UserTypeEnum.User;

    public override string ToString()
    {
        return $"Id:{Id}; UserName: {UserName}; Password: {Password}; Email: {Email}; Phone: {Phone}; Address: {Address}; FirstName: {FirstName}; LastName: {LastName}; UserType: {UserType}";
    }
}
