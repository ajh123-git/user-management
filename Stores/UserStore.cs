using UserManagementAPI.Models;

namespace UserManagementAPI.Stores;

public class UserStore
{
    private readonly List<User> _users = new();
    private readonly object _lock = new();
    private int _nextId = 1;

    public List<User> GetAll()
    {
        lock (_lock)
        {
            return _users.Select(CloneUser).ToList();
        }
    }

    public User? GetById(int id)
    {
        lock (_lock)
        {
            var user = _users.FirstOrDefault(currentUser => currentUser.Id == id);
            return user is null ? null : CloneUser(user);
        }
    }

    public User Add(string name, string email, int age)
    {
        lock (_lock)
        {
            var newUser = new User
            {
                Id = _nextId++,
                Name = Normalize(name),
                Email = Normalize(email),
                Age = age
            };

            _users.Add(newUser);
            return CloneUser(newUser);
        }
    }

    public User? Update(int id, string name, string email, int age)
    {
        lock (_lock)
        {
            var index = _users.FindIndex(user => user.Id == id);
            if (index < 0)
            {
                return null;
            }

            var updatedUser = new User
            {
                Id = id,
                Name = Normalize(name),
                Email = Normalize(email),
                Age = age
            };

            _users[index] = updatedUser;
            return CloneUser(updatedUser);
        }
    }

    public bool Delete(int id)
    {
        lock (_lock)
        {
            var index = _users.FindIndex(user => user.Id == id);
            if (index < 0)
            {
                return false;
            }

            _users.RemoveAt(index);
            return true;
        }
    }

    private static User CloneUser(User user)
    {
        return new User
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Age = user.Age
        };
    }

    private static string Normalize(string value)
    {
        return value.Trim();
    }
}
