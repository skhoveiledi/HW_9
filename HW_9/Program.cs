using System;
using System.IO;

class Program
{
    static string dbFile = "users.txt";
    static UserRepository userRepository = new UserRepository();
    static UserService userService = new UserService(userRepository);
    static MessageRepository messageRepository = new MessageRepository();
    static MessageService messageService = new MessageService(messageRepository);
    static string? currentUsername = null;
    static void Main()
    {

        Console.WriteLine("type exit to exit or help to show help menu");

        if (!File.Exists(dbFile))
            File.Create(dbFile).Close();

        while (true)
        {
            Console.Write("> ");
            string? input = Console.ReadLine();

            if (input == null)
                break;

            if (input.ToLower() == "exit")
                break;


            ProcessCommand(input);
        }
    }

    static void ProcessCommand(string input)
    {
        string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length < 1)
        {
            Console.WriteLine("Invalid command.");
            return;
        }

        string command = parts[0].ToLower();

        if (command == "register")
            RegisterUser(parts);
        else if (command == "login")
            LoginUser(parts);
        else if (command == "logout")
            LogoutUser();
        else if (command == "search")
            SearchUser(parts);
        else if (command == "send")
            SendMessage(parts);
        else if (command == "inbox")
            ShowInbox();
        else if (command == "whoami")
            WhoAmI();
        else if (command == "online")
            ShowOnlineUsers();
        else if (command == "changepass")
            ChangePasswordCommand();
        else if (command == "help")
        {
            ShowHelp();
        }
        else
            Console.WriteLine("Unknown command.");
    }

    static void RegisterUser(string[] parts)
    {
        string? username = GetArgument(parts, "--username");
        string? password = GetArgument(parts, "--password");

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            Console.WriteLine("register --username [username] --password [password]");
            return;
        }

        if (userService.UserExists(username!))
        {
            Console.WriteLine("User already registered.");
            return;
        }

        userService.RegisterUser(username!, password!);
        Console.WriteLine("Registered successfully.");
    }

    static void SearchUser(string[] parts)
    {
        if (!IsLoggedIn())
        {
            Console.WriteLine("Please login first.");
            return;
        }
        bool isfound = false;
        string? username = GetArgument(parts, "--username");

        if (string.IsNullOrEmpty(username))
        {
            Console.WriteLine("search --username [username]");
            return;
        }

        isfound = userService.SearchUser(username!);
        if (isfound)
            Console.WriteLine($"user {username} exsists");
        if(!isfound)
            Console.WriteLine("not found");


    }
    static void LoginUser(string[] parts)
    {
        string? username = GetArgument(parts, "--username");
        string? password = GetArgument(parts, "--password");

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            Console.WriteLine("Usage: login --username [name] --password [pass]");
            return;
        }

        if (userService.ValidateUser(username!, password!))
        {
            currentUsername = username;
            userService.SetStatus(currentUsername, StatusEnum.online);
            Console.WriteLine("Login successful.");
        }
        else
        {
            Console.WriteLine("Invalid username or password.");
        }

    }

    static void LogoutUser()
    {
        if (!IsLoggedIn())
        {
            Console.WriteLine("You are not logged in.");
            return;
        }
        if (currentUsername != null)
        {
            userService.SetStatus(currentUsername, StatusEnum.offline);
        }
        currentUsername = null;
        Console.WriteLine("Logged out.");
    }

    static void SendMessage(string[] parts)
    {
        if (!IsLoggedIn())
        {
            Console.WriteLine("Please login first.");
            return;
        }

        string? to = GetArgument(parts, "--to");
        string? text = GetArgument(parts, "--text");

        if (string.IsNullOrEmpty(to) || string.IsNullOrEmpty(text))
        {
            Console.WriteLine("send --to [username] --text [message]");
            return;
        }

        if (!userService.UserExists(to!))
        {
            Console.WriteLine("Receiver username does not exist.");
            return;
        }

        messageService.SendMessage(currentUsername!, to!, text!);
        Console.WriteLine("Message sent.");
    }

    static void ShowInbox()
    {
        if (!IsLoggedIn())
        {
            Console.WriteLine("Please login first.");
            return;
        }

        var inbox = messageService.GetInbox(currentUsername!);
        if (inbox.Count == 0)
        {
            Console.WriteLine("Inbox is empty.");
            return;
        }
        foreach (var msg in inbox)
        {
            var now = DateTime.Now;
            var dayHour = $"{now.Day}/{now.Hour}";
            Console.WriteLine($"from: {msg.SenderUsername} at {dayHour}");
            Console.WriteLine($"  {msg.Text}");
        }
    }

    static string? GetArgument(string[] parts, string argName)
    {
        int index = Array.IndexOf(parts, argName);
        if (index != -1 && index + 1 < parts.Length)
            return parts[index + 1];
        return null;
    }

    static bool IsLoggedIn()
    {
        return !string.IsNullOrEmpty(currentUsername);
    }
    static void ShowHelp()
    {
        Console.WriteLine("  register --username [name] --password [pass]   Register");
        Console.WriteLine("  login --username [name] --password [pass]      Login");
        Console.WriteLine("  logout                                         Logout");
        Console.WriteLine("  changepass                                     Change your password");
        Console.WriteLine("  search --username [name]                       Check username exists");
        Console.WriteLine("  send --to [name] --text [message]              Send message");
        Console.WriteLine("  inbox                                          Show inbox");
        Console.WriteLine("  whoami                                         Show current username and status");
        Console.WriteLine("  online                                         List online users");
        Console.WriteLine("  exit                                           exit app");
    }

    static void WhoAmI()
    {
        if (!IsLoggedIn())
        {
            Console.WriteLine("Not logged in.");
            return;
        }
        var status = userService.GetUserStatus(currentUsername!);
        Console.WriteLine($"you are '{currentUsername}' and you are {status}");
    }

    static void ShowOnlineUsers()
    {
        var list = userService.GetOnlineUsernames();
        if (list.Count == 0)
        {
            Console.WriteLine("No users online.");
            return;
        }
        Console.WriteLine("Online users:");
        foreach (var u in list)
        {
            Console.WriteLine(" - " + u);
        }
    }

    static void ChangePasswordCommand()
    {
        if (!IsLoggedIn())
        {
            Console.WriteLine("Please login first.");
            return;
        }

        Console.Write("Enter current password: ");
        var oldPass = Console.ReadLine();
        if (string.IsNullOrEmpty(oldPass))
        {
            Console.WriteLine("Cancelled.");
            return;
        }
        if (!userService.ValidateUser(currentUsername!, oldPass))
        {
            Console.WriteLine("Current password is incorrect. Logging out.");
            userService.SetStatus(currentUsername!, StatusEnum.offline);
            currentUsername = null;
            return;
        }

        Console.Write("Enter new password: ");
        var newPass = Console.ReadLine();
        if (string.IsNullOrEmpty(newPass))
        {
            Console.WriteLine("Cancelled.");
            return;
        }

        userService.ChangePassword(currentUsername!, oldPass, newPass);
        Console.WriteLine("Password changed.");
    }
}


