using System;
using System.Collections.Generic;
using System.IO;

public class UserRepository
{
    private string dbFile = "users.txt";

    public UserRepository()
    {
        if (!File.Exists(dbFile))
            File.Create(dbFile).Close();
    }

    public List<string> GetAllRawUsers()
    {
        var list = new List<string>();
        if (File.Exists(dbFile))
        {
            var lines = File.ReadAllLines(dbFile);
            foreach (var line in lines)
            {
                list.Add(line);
            }
        }
        return list;
    }

    public void AddUser(string username, string password)
    {
        File.AppendAllText(dbFile, $"{username}:{password}:offline{Environment.NewLine}");
    }

    public void UpdateUserStatus(string username, StatusEnum status)
    {
        if (!File.Exists(dbFile)) return;
        var lines = File.ReadAllLines(dbFile);
        var updated = new List<string>();
        foreach (var line in lines)
        {
            var sec = line.Split(':');
            if (sec.Length >= 2 && sec[0] == username)
            {
                string password = sec[1];
                string newLine = $"{username}:{password}:{status.ToString()}";
                updated.Add(newLine);
            }
            else
            {
                updated.Add(line);
            }
        }
        File.WriteAllLines(dbFile, updated);
    }

    public void UpdateUserPassword(string username, string newPassword)
    {
        if (!File.Exists(dbFile)) return;
        var lines = File.ReadAllLines(dbFile);
        var updated = new List<string>();
        foreach (var line in lines)
        {
            var sec = line.Split(':');
            if (sec.Length >= 2 && sec[0] == username)
            {
                string status = sec.Length >= 3 ? sec[2] : StatusEnum.offline.ToString();
                string newLine = $"{username}:{newPassword}:{status}";
                updated.Add(newLine);
            }
            else
            {
                updated.Add(line);
            }
        }
        File.WriteAllLines(dbFile, updated);
    }

    public List<string> GetOnlineUsernames()
    {
        var result = new List<string>();
        var lines = GetAllRawUsers();
        foreach (var line in lines)
        {
            var sec = line.Split(':');
            if (sec.Length >= 3)
            {
                if (sec[2] == StatusEnum.online.ToString())
                {
                    result.Add(sec[0]);
                }
            }
        }
        return result;
    }

    public StatusEnum GetUserStatus(string username)
    {
        var lines = GetAllRawUsers();
        foreach (var line in lines)
        {
            var sec = line.Split(':');
            if (sec.Length >= 2 && sec[0] == username)
            {
                if (sec.Length >= 3)
                {
                    if (sec[2] == StatusEnum.online.ToString()) return StatusEnum.online;
                    else return StatusEnum.offline;
                }
                return StatusEnum.offline;
            }
        }
        return StatusEnum.offline;
    }
}