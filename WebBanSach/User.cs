
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web;

    namespace WebBanSach
    {
        public class User
        {
            public string Username { get; set; }
            public string Password { get; set; }
            public string Role { get; set; }
            public string Phone { get; set; } 

            // Sửa lại constructor về 3 tham số
            public User(string username, string password, string role, string phone)
            {
                Username = username;
                Password = password;
                Role = role;
                Phone = phone; 
            }
        }
    }
