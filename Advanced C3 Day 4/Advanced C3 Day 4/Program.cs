namespace Advanced_C3_Day_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Ball ball1 = new Ball() { };

            Player p1 = new Player() { Id = 1 , Name = "messi"};
            Player p2 = new Player() { Id = 2, Name = "ronaldo" };
            Player p3 = new Player() { Id = 3, Name = "modric" };
            Player p4 = new Player() { Id = 4,Name = "vini" };

            Refree r1 = new Refree() { Id = 100, Name = "ahmed" };

            ball1.SetPosition(10, 20);

            ball1.onPositionChanged += p1.movePlayer;
            ball1.onPositionChanged += p2.movePlayer;
            ball1.onPositionChanged += p3.movePlayer;

            ball1.SetPosition(30, 40);

            Console.WriteLine(ball1);
            ball1.SetPosition(50, 60);

            ball1.onPositionChanged -= p3.movePlayer;
            ball1.onPositionChanged += p4.movePlayer;
            ball1.onPositionChanged += r1.moveRefree;

            Console.WriteLine("after replacment");
            ball1.SetPosition(80, 90);





        }
    }
}
