using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20250916_AgregationDemo
{
    public class Polyline
    {
        #region ---===   Data   ===---

        private Point2D[] _points;

        #endregion

        public Polyline(Point2D p1, Point2D p2)
        {
            _points = new Point2D[] { p1, p2 };
        }

        public void Add(Point2D p)
        { 
            Array.Resize(ref _points, _points.Length + 1);

            _points[_points.Length - 1] = p;
        }

        private bool IsValidIndex(int index)
        { 
            return (index < _points.Length) && (index >= 0);
        }

        public void Delete(int index)
        {
            // index validation
            if (!IsValidIndex(index))
            {
                return;
            }

            for (int i = index; i < _points.Length - 1; i++)
            {
                _points[i] = _points[i + 1];
            }

            Array.Resize(ref _points, _points.Length - 1);
        }

        public Point2D this[int index]
        {
            get 
            {
                // index validation

                return _points[index];
            }
            set 
            {
                // index validation

                _points[index] = value;
            }
        }

        public int Size
        {
            get
            { 
                return _points.Length;
            }
        }
    }
}
