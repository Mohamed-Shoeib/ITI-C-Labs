using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced_C3_Day_4
{
    internal class Player
    {
        public int Id {  get; set; }
        public string Name { get; set; }


        public override string ToString()
        {
            return $"{Id} , {Name}";
        }
        public void movePlayer(object sender,PositionChanged e)
        {
            Ball b1 = sender as Ball;
            Console.WriteLine($"from player {this} : ball position changed {b1.Position} and difference position ({e.DeltaX} ,{e.DeltaY})");
        }
    }
}
