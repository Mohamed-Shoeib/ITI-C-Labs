namespace Advanced_C__Day_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (myList<int> list = new myList<int>())
            {
                try
                {
                    list.Add(1);
                    list.Add(4);
                    list.Add(15);
                    list.Add(8);
                    list.Add(9);
                    list.Add(50);
                    list[10] = 3;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"error : {ex}");
                }

                list.Print();

            }

        }
    }
}

