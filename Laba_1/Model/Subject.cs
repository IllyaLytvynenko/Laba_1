using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba_1.Model
{
    internal class Subject
    {
        private int _id;
        private string _name;
        private Teacher _teacher;

        public int Id => _id;
        public string Name => _name;
        public Teacher Teacher => _teacher;

        public Subject(int id, string name, Teacher teacher)
        {
            _id = id;
            _name = name;
            _teacher = teacher;
        }
    }
}
