using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced_C__Day_3
{
    internal static class ListExtension 
    {
        public static List<string> find(List<string> s1, Func<string,bool> cond)
        {
            int index = 0;
            var result = new List<string>();
            foreach(var name in s1)
            {
                if(cond.Invoke(name))
                {
                    result.Add(name);
                }
            }
            return result;
        }

        public static List<string> findname(List<string> s1, Func<string, bool> cond)
        {
            int index = 0;
            var result = new List<string>();
            foreach (var name in s1)
            {
                if (cond.Invoke(name))
                {
                    result.Add(name);
                    index++;
                }
            }
            return result;
        }

        public static List<string> contain(this List<string> list, char letter)
        {
            var result = new List<string>();
            foreach (var name in list)
            {
                if (name.Contains(letter)) 
                {
                    result.Add(name);
                }
            }
            return result;
        }

    }
}
