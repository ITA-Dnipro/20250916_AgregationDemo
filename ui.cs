using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20250916_AgregationDemo
{
    internal class UI
    {
        public static void Show(Point2D p)
        {
            Console.SetCursorPosition(p.GetX(), p.GetY());            
            Console.Write($"{p}");
        }

        public static void Show(Polyline pl)
        {
            for (int i = 0; i < pl.Size - 1; i++)
            {
                Console.Write($"{pl[i]} - ");
            }
            Console.WriteLine(pl[pl.Size - 1]);
        }
    }
}
