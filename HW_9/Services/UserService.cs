using System.Collections.Generic;

public class UserService
{
    private UserRepository repo;

    public UserService(UserRepository repository)
    {
        repo = repository;
    }

    public bool UserExists(string username)
    {
        var users = repo.GetAllRawUsers();
        foreach (var user in users)
        {
            var sec = user.Split(':');
            if (sec.Length > 0 && sec[0] == username)
                return true;
        }
        return false;
    }

    public bool ValidateUser(string username, string password)
    {
        var users = repo.GetAllRawUsers();
        foreach (var user in users)
        {
            var sec = user.Split(':');
            if (sec.Length >= 2 && sec[0] == username && sec[1] == password)
                return true;
        }
        return false;
    }

    public void RegisterUser(string username, string password)
    {
        repo.AddUser(username, password);
    }

    public bool SearchUser(string username)
    {
        var users = repo.GetAllRawUsers();
        foreach (var user in users)
        {
            var sec = user.Split(':');
            if (sec.Length > 0 && sec[0] == username)
                return true;
        }
        return false;
    }

    public void SetStatus(string username, StatusEnum status)
    {
        repo.UpdateUserStatus(username, status);
    }

    public List<string> GetOnlineUsernames()
    {
        return repo.GetOnlineUsernames();
    }

    public StatusEnum GetUserStatus(string username)
    {
        return repo.GetUserStatus(username);
    }

    public bool ChangePassword(string username, string oldPassword, string newPassword)
    {
        if (!ValidateUser(username, oldPassword))
        {
            return false;
        }

        repo.UpdateUserPassword(username, newPassword);
        return true;
    }
}