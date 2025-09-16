namespace _20250916_AgregationDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Point2D p1 = new Point2D(12, 8);

            //Console.ForegroundColor = ConsoleColor.Green;
            //UI.Show(p1);

            Point2D p2 = new Point2D();

            Point2D p3 = new Point2D(15);

            //Console.ForegroundColor = ConsoleColor.Cyan;
            //UI.Show(p3);

            Point2D p4 = new Point2D(12, 22);

            //UI.Show(p4);

            //Console.ReadKey();
            //Console.Clear();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Work with polyline:");

            Polyline pl1 = new Polyline(p3, p4);

            UI.Show(pl1);

            Console.ForegroundColor = ConsoleColor.Red;
            pl1.Add(p1);
            pl1.Add(new Point2D(33, 18));

            UI.Show(pl1);

            Console.ForegroundColor = ConsoleColor.Magenta;
            pl1.Delete(3);
            pl1.Delete(0);

            UI.Show(pl1);
        }
    }
}
