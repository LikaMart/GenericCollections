using GenericCollections.Models;

namespace GenericCollections.Services;

public class CarRentStudioSevice
{
    private List<User> _users;
    private List<Car> _cars;
    private List<CarRentHistory> _carsHistory;
    private List<UserFavoriteCars> _favorites;

    public CarRentStudioSevice()
    {
        _users = new List<User>();
        _cars = new List<Car>();
        _carsHistory = new List<CarRentHistory>();
        _favorites = new List<UserFavoriteCars>();
    }

    #region UserService
    public void RegisterNewUser(string userName, string password, string email)
    {
        var existingUser = GetUserByName(userName);
        if (existingUser != null)
        {
            throw new ArgumentException("such user already exists");
        }

        var user = new User
        {
            UserName = userName,
            Password = password,
            Email = email
        };
        _users.Add(user);
    }

    public List<User> GetUsers()
    {
        return _users;
    }

    public User GetUserById(Guid id)
    {
        foreach (var user in _users)
        {
            if (user.Id == id)
            {
                return user;
            }
        }

        return null;
    }

    public User GetUserByName(string userName)
    {
        foreach (var user in _users)
        {
            if(user.UserName == userName)
            {
                return user;
            }
        }

        return null;
    }

    public string GetContactInfo(Guid id)
    {
        var user = GetUserById(id);
        if (user == null)
        {
            throw new ArgumentException("User not found");
        }

        return $"Email: {user.Email}, Phone: {user.Phone ?? "N/A"}, Address:{user.Address ?? "N/A"}";
    }

    public void UpdateProfileForUser(Guid id, string? firstName = null,
        string? lastName = null, string? phone = null, string? address = null)
    {
        var user = GetUserById(id);
        if (user == null)
        {
            throw new ArgumentException("User not found");
        }

        if (!string.IsNullOrEmpty(firstName))
        {
            user.FirstName = firstName;
        }

        if (!string.IsNullOrEmpty(lastName))
        {
            user.LastName = lastName;
        }

        if (!string.IsNullOrEmpty(phone))
        {
            user.Phone = phone;
        }

        if (!string.IsNullOrEmpty(address))
        {
            user.Address = address;
        }
    }
    #endregion

    #region AdminService
    public void AddNewCar(Car car)
    {
        var existCar = GetCarById(car.Id);
        if (existCar != null)
        {
            throw new ArgumentException("such car already exists");
        }

        _cars.Add(car);
    }

    public void RemoveCar(Guid Id)
    {
        var car = GetCarById(Id);
        if (car == null)
        {
            throw new ArgumentException("Car not found");
        }

        _cars.Remove(car);
    }

    public Car GetCarById(Guid Id)
    {
        foreach (var item in _cars)
        {
            if(item.Id == Id)
            {
                return item;
            }
        }

        return null;
    }

    public List<Car> GetCars()
    {
        return _cars;
    }

    public void UpdateCarInfo(Guid Id,Car newInfo)
    {
        var car = GetCarById(Id);
        if (car == null)
        {
            throw new ArgumentException("Car not found");
        }
        car.Name = newInfo.Name;
        car.Description = newInfo.Description;
        car.ReleaseDate = newInfo.ReleaseDate;
        car.TransmisionType = newInfo.TransmisionType;
        car.Price = newInfo.Price;
        car.CarInReserveQuantity = newInfo.CarInReserveQuantity;

    }

    public void DeleteuserById(Guid Id)
    {
        var user = GetUserById(Id);
        if (user == null)
        {
            throw new ArgumentException("User not found");
        }
        _users.Remove(user);
    }

    public void MakeUserAdmin(Guid Id)
    {
        var user = GetUserById(Id);
        if (user == null)
        {
            throw new ArgumentException("User not found");
        }
        user.UserType = Models.Enums.UserTypeEnum.Admin;
    }

    public void UpdateUserType(Guid Id, Models.Enums.UserTypeEnum newType)
    {
        var user = GetUserById(Id);
        if (user == null)
        {
            throw new ArgumentException("User not found");
        }
        user.UserType = newType;
    }

    #endregion

    #region CarRentService

    public void MakeNewRent(Guid userId, Guid carId, int duration)
    {
        var user = GetUserById(userId);
        if (user == null)
        {
            throw new ArgumentException("User not found");
        }

        var car = GetCarById(carId);
        if (car == null)
        {
            throw new ArgumentException("Car not found");
        }

        if (car.CarInReserveQuantity <= 0)
        {
            throw new InvalidOperationException("Car is not available for rent");
        }

        var rentHistory = new CarRentHistory
        {
            UserId = userId,
            CarId = carId,
            RentDate = DateTime.Now,
            Duration = duration,
            RentStatus = Models.Enums.CarRentStatusEnum.InProgress,
            TotalCost = car.Price * duration
        };

        _carsHistory.Add(rentHistory);
        car.CarInReserveQuantity--;
    }

    public void ReturnCarSucess(Guid rentHistoryId)
    {
        var rentHistory = _carsHistory.FirstOrDefault(r => r.Id == rentHistoryId);
        if (rentHistory == null)
        {
            throw new ArgumentException("Rent history not found");
        }

        if (rentHistory.RentStatus != Models.Enums.CarRentStatusEnum.InProgress)
        {
            throw new InvalidOperationException("Car has already been returned or the rent is not in progress");
        }

        var car = GetCarById(rentHistory.CarId);
        if (car == null)
        {
            throw new ArgumentException("Car not found");
        }

        rentHistory.EndDate = DateTime.Now;
        rentHistory.RentStatus = Models.Enums.CarRentStatusEnum.Completed;
        car.CarInReserveQuantity++;
    }

    public void ReturnWithStatus(Guid rentHistoryId, Models.Enums.CarRentStatusEnum status)
    {
        var rentHistory = _carsHistory.FirstOrDefault(r => r.Id == rentHistoryId);
        if (rentHistory == null)
        {
            throw new ArgumentException("Rent history not found");
        }

        if (rentHistory.RentStatus != Models.Enums.CarRentStatusEnum.InProgress)
        {
            throw new InvalidOperationException("Car has already been returned or the rent is not in progress");
        }

        var car = GetCarById(rentHistory.CarId);
        if (car == null)
        {
            throw new ArgumentException("Car not found");
        }
        rentHistory.EndDate = DateTime.Now;
        rentHistory.RentStatus = status;

        if (status == Models.Enums.CarRentStatusEnum.Completed)
        {
            car.CarInReserveQuantity++;
        }
    }

    public void UpdateRentHistory(Guid rentHistoryId, int? duration = null)
    {
        var rentHistory = _carsHistory.FirstOrDefault(r => r.Id == rentHistoryId);
        if (rentHistory == null)
        {
            throw new ArgumentException("Rent history not found");
        }

        if (duration.HasValue)
        {
            rentHistory.Duration = duration.Value;
        }

        var car = GetCarById(rentHistory.CarId);
        if (car == null)
        {
            throw new ArgumentException("Car not found");
        }

        rentHistory.TotalCost = car.Price * rentHistory.Duration;
    }

    #endregion

    #region UserFavoriteCars
    public void AddToFavorites(Guid userId, Guid carId, string? note = null)
    {
        var user = GetUserById(userId);
        if (user == null)
        {
            throw new ArgumentException("User not found");
        }

        var car = GetCarById(carId);
        if (car == null)
        {
            throw new ArgumentException("Car not found");
        }

        var favorite = new UserFavoriteCars
        {
            UserId = userId,
            CarId = carId,
            Note = note
        };

        _favorites.Add(favorite);
    }

    public void RemoveFromFavorites(Guid userId, Guid carId)
    {
        var favorite = _favorites.FirstOrDefault(f => f.UserId == userId && f.CarId == carId);
        if (favorite == null)
        {
            throw new ArgumentException("Favorite not found");
        }
        _favorites.Remove(favorite);
    }

    public List<UserFavoriteCars> GetFavoritesForUser(Guid userId)
    {
        return _favorites.Where(f => f.UserId == userId).ToList();
    }

    public void UpdateNoteForFavorite(Guid userId, Guid carId, string note)
    {
        var favorite = _favorites.FirstOrDefault(f => f.UserId == userId && f.CarId == carId);
        if (favorite == null)
        {
            throw new ArgumentException("Favorite not found");
        }

        favorite.Note = note;
    }

    #endregion
}

