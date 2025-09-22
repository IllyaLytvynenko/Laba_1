using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba_1.Service
{
    internal class AuthSC
    {
        private readonly List<User> _users;
        public AuthSC()
        {
            _users = new List<User>
            {
                new Admin("1", "Admin", "User", "admin@gmail.com", "admin123", "admin", "1234567890"),
                new Teacher("2", "John", "Doe", "johndoe@gmail.com", "teacher123", "johndoe", "0987654321"),
                new Admin("3", "Jane", "Smith", "janesmith@gmail.com", "admin456", "janesmith", "1122334455"),
                new User("4", "Regular", "User", "user@gmail.com", "user123", "regularuser", "6677889900"),
            };

        }
        public User? Authenticate(string login, string password)
        {
            return _users.FirstOrDefault(u => u.userLogin == login && u.userPassword == password);
        }




    }
}
