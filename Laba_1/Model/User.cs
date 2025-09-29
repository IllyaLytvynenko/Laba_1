using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba_1.Model
{
    internal class User
    {
        public string UserID { get; set; }
        public string UserName { get; set; }
        public string UserSurname { get; set; }
        public string UserEmail { get; set; }
        public string UserPassword { get; set; }
        public string UserLogin { get; set; }
        public string UserPhone { get; set; }
        public UserRole Role { get; protected set; }

        public User(string userID, string userName, string userSurname, string userEmail, string userPassword, string userLogin, string userPhone)
        {
            UserID = userID ?? throw new ArgumentNullException(nameof(userID));
            UserName = userName ?? throw new ArgumentNullException(nameof(userName));
            UserSurname = userSurname ?? throw new ArgumentNullException(nameof(userSurname));
            UserEmail = userEmail ?? throw new ArgumentNullException(nameof(userEmail));
            UserPassword = userPassword ?? throw new ArgumentNullException(nameof(userPassword));
            UserLogin = userLogin ?? throw new ArgumentNullException(nameof(userLogin));
            UserPhone = userPhone ?? throw new ArgumentNullException(nameof(userPhone));
            Role = UserRole.User;
        }
    }

    public enum UserRole
    {
        Admin,
        Teacher,
        Student,
        User
    }
}




