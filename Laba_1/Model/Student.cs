using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba_1.Model
{
    internal class Student: User
    {
        public string StudentID { get; set; }
        public string Group { get; set; }
        public List<string> Courses { get; set; }

        public Student(
            string userID,
            string userName,
            string userSurname,
            string userEmail,
            string userPassword,
            string userLogin,
            string userPhone,
            string studentID,
            string group,
            List<string> courses)
            : base(userID, userName, userSurname, userEmail, userPassword, userLogin, userPhone)
        {
            StudentID = studentID ?? throw new ArgumentNullException(nameof(studentID));
            Group = group ?? throw new ArgumentNullException(nameof(group));
            Courses = courses ?? new List<string>();
            Role = UserRole.Student;
        }
    }

}
