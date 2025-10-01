using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW_9.Model
{
    public class User
    {
        public string Username { get; set;}
        public string Password { get; set;}
        public StatusEnum Status { get; set; } = StatusEnum.online;

        public User() { }

        public User(string username, string password)
        {
            Username = username;
            Password = password;
        }
    }
    
}