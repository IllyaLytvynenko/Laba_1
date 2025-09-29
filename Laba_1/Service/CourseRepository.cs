using Laba_1.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba_1.Service
{
    internal class CourseRepository
    {
        private List<Course> _courses;

        public CourseRepository()
        {
            _courses = new List<Course>();
        }

        public void AddCourse(Course course)
        {
            _courses.Add(course);
        }

        public IEnumerable<Course> GetAllCourses()
        {
            return _courses;
        }
    }
}

