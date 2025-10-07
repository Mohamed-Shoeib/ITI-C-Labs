namespace Advanced_C__Day_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> namelist = ["mai", "ahmed", "jo", "mohamed", "omar", "ashraf", "amal"];

            var res = ListExtension.find(namelist, name => name.Length > 3);
            foreach (var name in res)
            {
                Console.WriteLine(name);
            }
            //// ------------------------------------- //

            var namestartwithA = ListExtension.find(namelist, name => name[0] == 'a');
            foreach (var name in namestartwithA)
            {
                Console.WriteLine(name);
            }

            //// ------------------------------------- //

            var namestartendwithd = ListExtension.find(namelist, name => name[name.Length - 1] == 'd');
            foreach (var name in namestartendwithd)
            {
                Console.WriteLine(name);
            }

            // ------------------------------------- //

            var nameslist = new List<string> { "ahmed", "yousef", "mona", "ali", "mahmoud" };
            var containletter = nameslist.contain('y');

            Console.WriteLine("names containing 'y':");
            foreach (var name in containletter)
            {
                Console.WriteLine(name);
            }
        }
    }
}
