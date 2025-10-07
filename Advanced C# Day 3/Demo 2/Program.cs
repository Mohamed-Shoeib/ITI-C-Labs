namespace Demo_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new Student() { Id = 10, Name = "ahmed"};
            Student s2 = new Student() { Id = 10, Name = "ahmed" };
            Student s3 = new Student() { Id = 30, Name = "mohamed" };
            Student s4 = new Student() { Id = 40, Name = "ashraf" };

            //Console.WriteLine(s1);

            s1 = s2;
            Console.WriteLine(object.ReferenceEquals(s1,s2));

            Department d1 = new Department() { Dept_id = 1 , Dept_Name = ".net"};

            d1.Add(s1);
            d1.Add(s2);
            d1.Add(s3);
            d1.Add(s4);

            Console.WriteLine(d1);
            d1.print();

            s1.AbsentDays = 4;
            //Console.WriteLine(s1);

            Console.WriteLine(d1);
            d1.print();

            Club c1 = new Club() {ClubName = "mansoura"};
            c1.AddStudent(s1);
            c1.AddStudent(s2);
            c1.AddStudent(s3);

            c1.print();
        }
    }
}
