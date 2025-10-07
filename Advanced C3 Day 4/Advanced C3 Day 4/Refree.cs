using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced_C3_Day_4
{
    internal class Refree
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public override string ToString()
        {
            return $"{Id} , {Name}";
        }
        public void moveRefree(object sender,PositionChanged e)
        {
            Ball b1 = sender as Ball;
            Console.WriteLine($"from refree {Name} : ball position changed {b1.Position}");
        }

    }
}
