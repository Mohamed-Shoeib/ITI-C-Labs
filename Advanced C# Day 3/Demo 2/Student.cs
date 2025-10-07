using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_2
{
    internal class Student
    {
        public Action<Student> studentFired;
        public int Id { get; set; }

        public string Name { get; set; }

        int absentDays;

        public Student()
        {
            absentDays = 0;
        }

        public int AbsentDays
        {
            get
            {
                return absentDays;
            }
            set
            {
                absentDays += value;
                if (absentDays > 3)
                {
                    studentFired?.Invoke(this);
                }
            }
        }

        public override string ToString()
        {
            return $"{Id}- {Name}-{absentDays}";
        }

        public override bool Equals(object? obj)
        {
            if (obj == null)
            {
                return false;
            }
            if (obj != obj.GetType())
            {
                return false;
            }
            Student s1 = (Student) obj;
            return Id == s1.Id && Name == s1.Name  ;
        }
    }
}
