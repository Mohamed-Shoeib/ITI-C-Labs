using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced_C3_Day_4
{
    internal struct Point
    {
        public int X {  get; set; }
        public int Y { get; set; }

        public override string ToString()
        {
            return $"{X} , {Y}";
        }
    }
}
