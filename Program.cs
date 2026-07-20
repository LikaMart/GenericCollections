using GenericCollections.Models;
using GenericCollections.Models.Enums;
using GenericCollections.Services;

Console.WriteLine("Welcome to Car Rent Studio");
CarRentStudioSevice _services = new CarRentStudioSevice();

while (true)
{
    Console.WriteLine();
    Console.WriteLine(" Mtavari Menu ");
    Console.WriteLine("1 - Useris funqciebi");
    Console.WriteLine("2 - Manqanebis martva (Admin)");
    Console.WriteLine("3 - Gaqiravebis martva");
    Console.WriteLine("4 - Sayvareli manqanebi (Favorites)");
    Console.WriteLine("0 - Gasvla");
    Console.Write("Airchie: ");
    var mainChoice = Console.ReadLine();

    switch (mainChoice)
    {
        case "1":
            UserMenu();
            break;
        case "2":
            CarMenu();
            break;
        case "3":
            RentMenu();
            break;
        case "4":
            FavoritesMenu();
            break;
        case "0":
            Console.WriteLine("Nakhvamdis!");
            return;
        default:
            Console.WriteLine("Aseti operacia ar arsebobs");
            break;
    }
}

void UserMenu()
{
    while (true)
    {
        Console.WriteLine();
        Console.WriteLine(" Useris funqciebi ");
        Console.WriteLine("1 - Register New User");
        Console.WriteLine("2 - Yvela Useris Naxva");
        Console.WriteLine("3 - Useris ganaxleba");
        Console.WriteLine("4 - Kontaqtis Info");
        Console.WriteLine("5 - Profilis Ganaxleba");
        Console.WriteLine("6 - Useris Washla");
        Console.WriteLine("7 - Gaxdi Admin-i");
        Console.WriteLine("8 - Useris Tipis Shecvla");
        Console.WriteLine("0 - Ukan");
        Console.Write("Airchie: ");
        var choice = Console.ReadLine();

        try
        {
            switch (choice)
            {
                case "1":
                    Console.WriteLine("Enter UserName");
                    var userName = Console.ReadLine();
                    Console.WriteLine("Enter Password");
                    var password = Console.ReadLine();
                    Console.WriteLine("Enter Email");
                    var email = Console.ReadLine();
                    _services.RegisterNewUser(userName, password, email);
                    Console.WriteLine("Registrirebulia");
                    break;

                case "2":
                    var users = _services.GetUsers();
                    if (users.Count == 0)
                    {
                        Console.WriteLine("Aravin ar aris registrirebuli");
                    }
                    foreach (var userForPrint in users)
                    {
                        Console.WriteLine(userForPrint);
                    }
                    break;

                case "3":
                    Console.WriteLine("Enter UserName");
                    var userNameToFind = Console.ReadLine();
                    var user = _services.GetUserByName(userNameToFind);
                    if (user != null)
                    {
                        Console.WriteLine($"User found: {user}");
                    }
                    else
                    {
                        Console.WriteLine("User not found");
                    }
                    break;

                case "4":
                    var contactId = ReadGuid("Chaweret Useris Id");
                    var info = _services.GetContactInfo(contactId);
                    Console.WriteLine(info);
                    break;

                case "5":
                    var updateId = ReadGuid("Chaweret Useris Id");
                    Console.WriteLine("Akhali Saxeli (an Enter tu ar gsurt shecvla)");
                    var newFirstName = Console.ReadLine();
                    Console.WriteLine("Akhali Gvari (an Enter)");
                    var newLastName = Console.ReadLine();
                    Console.WriteLine("Akhali Nomeri (an Enter)");
                    var newPhone = Console.ReadLine();
                    Console.WriteLine("Akhali Misamarti (an Enter)");
                    var newAddress = Console.ReadLine();
                    _services.UpdateProfileForUser(updateId, newFirstName, newLastName, newPhone, newAddress);
                    Console.WriteLine("Profili Ganakhldnen");
                    break;

                case "6":
                    var deleteId = ReadGuid("Chaweret Useris Id");
                    _services.DeleteuserById(deleteId);
                    Console.WriteLine("Useri Waishala");
                    break;

                case "7":
                    var adminId = ReadGuid("Chaweret Useris Id");
                    _services.MakeUserAdmin(adminId);
                    Console.WriteLine("Ukve Admin-ia");
                    break;

                case "8":
                    var typeId = ReadGuid("Chaweret Useris Id");
                    var newType = ReadEnum<UserTypeEnum>("Airchie Tipi (Admin / User / Guest)");
                    _services.UpdateUserType(typeId, newType);
                    Console.WriteLine("Tipi Shecvlili");
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Aseti operacia ar arsebobs");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Shecdoma: " + ex.Message);
        }
    }
}

void CarMenu()
{
    while (true)
    {
        Console.WriteLine();
        Console.WriteLine("--- Manqanebis Martva ---");
        Console.WriteLine("1 - Akhali Manqanis Damateba");
        Console.WriteLine("2 - Manqanis Washla");
        Console.WriteLine("3 - Yvela Manqanis Naxva");
        Console.WriteLine("4 - Manqanis Info Ganaxleba");
        Console.WriteLine("0 - Ukan");
        Console.Write("Airchie: ");
        var choice = Console.ReadLine();

        try
        {
            switch (choice)
            {
                case "1":
                    Console.WriteLine("Manqanis Saxeli");
                    var name = Console.ReadLine();
                    Console.WriteLine("Aghwera (an Enter)");
                    var description = Console.ReadLine();
                    Console.WriteLine("Gamosvlis Tarigi (magalitad 2020-05-01)");
                    var releaseDate = ReadDate();
                    var transmisionType = ReadEnum<TransmisionTypeEnum>("Airchie Transmisia (Manual / Automatic / SemiAutomatic)");
                    Console.WriteLine("Fasi");
                    var price = ReadDecimal();
                    Console.WriteLine("Raodenoba Saqiraveblad");
                    var quantity = ReadInt();

                    var newCar = new Car
                    {
                        Name = name,
                        Description = description,
                        ReleaseDate = releaseDate,
                        TransmisionType = transmisionType,
                        Price = price,
                        CarInReserveQuantity = quantity
                    };
                    _services.AddNewCar(newCar);
                    Console.WriteLine("Manqana Damatebulia");
                    break;

                case "2":
                    var removeId = ReadGuid("Chaweret Manqanis Id");
                    _services.RemoveCar(removeId);
                    Console.WriteLine("Manqana Waishala");
                    break;

                case "3":
                    var cars = _services.GetCars();
                    if (cars.Count == 0)
                    {
                        Console.WriteLine("Aravitari Manqana ar arsebobs");
                    }
                    foreach (var car in cars)
                    {
                        Console.WriteLine(car);
                    }
                    break;

                case "4":
                    var updateCarId = ReadGuid("Chaweret Manqanis Id");
                    Console.WriteLine("Akhali Saxeli");
                    var updName = Console.ReadLine();
                    Console.WriteLine("Akhali Aghwera");
                    var updDescription = Console.ReadLine();
                    Console.WriteLine("Akhali Gamosvlis Tarigi");
                    var updReleaseDate = ReadDate();
                    var updTransmisionType = ReadEnum<TransmisionTypeEnum>("Airchie Transmisia (Manual / Automatic / SemiAutomatic)");
                    Console.WriteLine("Akhali Fasi");
                    var updPrice = ReadDecimal();
                    Console.WriteLine("Akhali Raodenoba");
                    var updQuantity = ReadInt();

                    var updatedInfo = new Car
                    {
                        Name = updName,
                        Description = updDescription,
                        ReleaseDate = updReleaseDate,
                        TransmisionType = updTransmisionType,
                        Price = updPrice,
                        CarInReserveQuantity = updQuantity
                    };
                    _services.UpdateCarInfo(updateCarId, updatedInfo);
                    Console.WriteLine("Info Ganaxldnen");
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Aseti operacia ar arsebobs");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Shecdoma: " + ex.Message);
        }
    }
}

void RentMenu()
{
    while (true)
    {
        Console.WriteLine();
        Console.WriteLine("--- Gaqiravebis Martva ---");
        Console.WriteLine("1 - Akhali Gaqiraveba");
        Console.WriteLine("2 - Manqanis Dabruneba (Warmatebit)");
        Console.WriteLine("3 - Dabruneba Statusit");
        Console.WriteLine("4 - Gaqiravebis Ganaxleba");
        Console.WriteLine("0 - Ukan");
        Console.Write("Airchie: ");
        var choice = Console.ReadLine();

        try
        {
            switch (choice)
            {
                case "1":
                    var userId = ReadGuid("Chaweret Useris Id");
                    var carId = ReadGuid("Chaweret Manqanis Id");
                    Console.WriteLine("Ramden Dghes Iqiravebt");
                    var duration = ReadInt();
                    _services.MakeNewRent(userId, carId, duration);
                    Console.WriteLine("Gaqiraveba Damushavda");
                    break;

                case "2":
                    var rentIdSuccess = ReadGuid("Chaweret Gaqiravebis Id");
                    _services.ReturnCarSucess(rentIdSuccess);
                    Console.WriteLine("Manqana Dabrunebulia");
                    break;

                case "3":
                    var rentIdStatus = ReadGuid("Chaweret Gaqiravebis Id");
                    var status = ReadEnum<CarRentStatusEnum>("Airchie Statusi (InProgress / Completed / Cancelled / Delayed / Damaged / Delivering)");
                    _services.ReturnWithStatus(rentIdStatus, status);
                    Console.WriteLine("Statusi Ganaxldnen");
                    break;

                case "4":
                    var updateRentId = ReadGuid("Chaweret Gaqiravebis Id");
                    Console.WriteLine("Akhali Xangrdzlivoba (an Enter tu ar gsurt shecvla)");
                    var durationInput = Console.ReadLine();
                    int? newDuration = string.IsNullOrWhiteSpace(durationInput) ? null : int.Parse(durationInput);
                    _services.UpdateRentHistory(updateRentId, newDuration);
                    Console.WriteLine("Ganaxldnen");
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Aseti operacia ar arsebobs");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Shecdoma: " + ex.Message);
        }
    }
}

void FavoritesMenu()
{
    while (true)
    {
        Console.WriteLine();
        Console.WriteLine("--- Sayvarel Manqanebi ---");
        Console.WriteLine("1 - Favoritebshi Damateba");
        Console.WriteLine("2 - Favoritebidan Washla");
        Console.WriteLine("3 - Useris Favoritebis Naxva");
        Console.WriteLine("4 - Shenishvnis Ganaxleba");
        Console.WriteLine("0 - Ukan");
        Console.Write("Airchie: ");
        var choice = Console.ReadLine();

        try
        {
            switch (choice)
            {
                case "1":
                    var userId = ReadGuid("Chaweret Useris Id");
                    var carId = ReadGuid("Chaweret Manqanis Id");
                    Console.WriteLine("Shenishvna (an Enter)");
                    var note = Console.ReadLine();
                    _services.AddToFavorites(userId, carId, note);
                    Console.WriteLine("Damatebulia Favoritebshi");
                    break;

                case "2":
                    var removeUserId = ReadGuid("Chaweret Useris Id");
                    var removeCarId = ReadGuid("Chaweret Manqanis Id");
                    _services.RemoveFromFavorites(removeUserId, removeCarId);
                    Console.WriteLine("Waishala Favoritebidan");
                    break;

                case "3":
                    var forUserId = ReadGuid("Chaweret Useris Id");
                    var favorites = _services.GetFavoritesForUser(forUserId);
                    if (favorites.Count == 0)
                    {
                        Console.WriteLine("Ar Aqvs Aravitari Favoriti");
                    }
                    foreach (var favorite in favorites)
                    {
                        Console.WriteLine(favorite);
                    }
                    break;

                case "4":
                    var noteUserId = ReadGuid("Chaweret Useris Id");
                    var noteCarId = ReadGuid("Chaweret Manqanis Id");
                    Console.WriteLine("Akhali Shenishvna");
                    var newNote = Console.ReadLine();
                    _services.UpdateNoteForFavorite(noteUserId, noteCarId, newNote);
                    Console.WriteLine("Shenishvna Ganaxldnen");
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Aseti operacia ar arsebobs");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Shecdoma: " + ex.Message);
        }
    }
}

// --- Damxmare MeTodebi Shetanili Monacemebis Shesamowmeblad ---

Guid ReadGuid(string message)
{
    while (true)
    {
        Console.WriteLine(message);
        var input = Console.ReadLine();
        if (Guid.TryParse(input, out var result))
        {
            return result;
        }
        Console.WriteLine("Arasworia Id, Isev Scadet");
    }
}

int ReadInt()
{
    while (true)
    {
        var input = Console.ReadLine();
        if (int.TryParse(input, out var result))
        {
            return result;
        }
        Console.WriteLine("Chaweret Ricxvi");
    }
}

decimal ReadDecimal()
{
    while (true)
    {
        var input = Console.ReadLine();
        if (decimal.TryParse(input, out var result))
        {
            return result;
        }
        Console.WriteLine("Chaweret Ricxvi");
    }
}

DateTime ReadDate()
{
    while (true)
    {
        var input = Console.ReadLine();
        if (DateTime.TryParse(input, out var result))
        {
            return result;
        }
        Console.WriteLine("Arasworia Tarigi, Magalitad: 2020-05-01");
    }
}

TEnum ReadEnum<TEnum>(string message) where TEnum : struct
{
    while (true)
    {
        Console.WriteLine(message);
        var input = Console.ReadLine();
        if (Enum.TryParse<TEnum>(input, true, out var result))
        {
            return result;
        }
        Console.WriteLine("Arasworia, Isev Scadet");
    }
}