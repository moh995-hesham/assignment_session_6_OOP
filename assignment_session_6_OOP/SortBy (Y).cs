using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_session_6_OOP
{
    internal class SortBy__Y_ : IComparer<Point_3D>
    {
        public int Compare(Point_3D? c, Point_3D? d)
        {
            if (c.Y > d?.Y) { return 1; }
            else if (c.Y < d?.Y) return -1;
            else return 0;
        }
    }
}
