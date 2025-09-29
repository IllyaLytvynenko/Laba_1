using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba_1.Model
{
    internal class Course
    {// приватні поля
        private int _id;
        private string _title;
        private string _description;
        private List<Subject> _subjects;

        // публічні властивості
        public int Id => _id;
        public string Title => _title;
        public string Description => _description;

        public List<Subject> Subjects { get; } = new();

        // конструктор
        public Course(int id, string title, string description)
        {
            _id = id;
            _title = title;
            _description = description;
            _subjects = new List<Subject>();
        }

        // публічний метод
        public void AddSubject(Subject subject)
        {
            _subjects.Add(subject);
        }
    }
}



