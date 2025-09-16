using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20250916_AgregationDemo
{
    public class Point2D
    {
        #region ---====   Data   ===---

        private int _x;
        private int _y;

        #endregion

        // default ctor
        public Point2D() : this(0, 0)
        {
            //_x = 0;
            //_y = 0;
        }

        public Point2D(int coord) : this(coord, coord)
        {
            //_x = coord;
            //_y = coord;
        }

        /// <summary>
        /// Загальна інформація про ф-юю
        /// </summary>
        /// <param name="x">перший агрумент Х</param>
        /// <param name="y">другий агрумент Y</param>
        public Point2D(int x, int y)
        {
            _x = x;
            _y = y;
        }

        #region Getters / Setters

        public int GetX()
        { 
            return _x;
        }

        public int GetY()
        {
            return _y;
        }

        public void SetX(int x)
        {
            // validation
            if (x < 0)
            {
                return;
            }

            _x = x;
        }

        public void SetY(int y)
        {
            // validation
            if (y < 0)
            {
                return;
            }

            _y = y;
        }

        #endregion

        public override string ToString()
        {
            return $"({_x},{_y})";
        }
    }
}
