using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_2
{
    internal class Club
    {
        public string ClubName { get; set; }

        List<Student> students = new List<Student>();

        public void AddStudent(Student s)
        {
            students.Add(s);
        }

        public void RemoveStudent(Student s)
        {
            students.Remove(s);
        }

        public void print()
        {
            foreach (Student s in students)
            {
                Console.WriteLine(s);
            }
        }
    }
}
