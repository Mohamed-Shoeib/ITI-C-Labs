using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_2
{
    internal class Department
    {
        public int Dept_id { get; set; }

        public string Dept_Name { get; set; }

        List<Student> students = new List<Student>();

        public void Add(Student s)
        {
            students.Add(s);
            s.studentFired += Remove; 
        }

        public void Remove(Student s)
        {
            students.Remove(s);
        }

        public void print()
        {
            foreach (var s in students)
            {
                Console.WriteLine(s);
            }
        }

        public override string ToString()
        {
            return $"{Dept_Name} conatain {students.Count} students";
        }

    }
}
