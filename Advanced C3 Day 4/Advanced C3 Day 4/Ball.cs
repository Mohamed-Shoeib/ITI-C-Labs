using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced_C3_Day_4
{
    class PositionChanged()
    {
        public int DeltaX {  get; set; }
        public int DeltaY { get; set; }
    }
    internal class Ball
    {
        Point position;

        public event EventHandler<PositionChanged> onPositionChanged;

        internal Point Position 
        {
            get => position;
            set
            {
                position = value;
            }
        }

        public void SetPosition(int x , int y)
        {
            PositionChanged e = new PositionChanged() { DeltaX =  x - position.X , DeltaY =  y - position.Y };
            position.X = x;
            position.Y = y;
            onPositionChanged?.Invoke(this,e);
        }

        public override string ToString()
        {
            return $"ball position {position}";
        }
    }
}
