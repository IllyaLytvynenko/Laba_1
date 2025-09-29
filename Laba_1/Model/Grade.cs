using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba_1.Model
{
    internal class Grade
    {
        private int _value;
        private string _comment;
        private DateTime _date;

        public int Value => _value;
        public string Comment => _comment;
        public DateTime Date => _date;

        public Grade(int value, string comment)
        {
            _value = value;
            _comment = comment;
            _date = DateTime.Now;
        }
    }
}
