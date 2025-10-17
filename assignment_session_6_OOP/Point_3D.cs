using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_session_6_OOP
{
    internal class Point_3D : IComparable<Point_3D> ,ICloneable
    {
        public int X {  get; set; }
        public int Y {  get; set; }
        public int Z { get; set; }
        public Point_3D() 
        { 

        }
        public Point_3D(int x,int y,int z )
        {
            X = x;
            Y = y;
            Z = z;
        }

        public override string ToString()
        {
            return $"Point Coordinates: ({X}, {Y}, {Z})";
        }

        public int CompareTo(Point_3D? pointt2)
        {
            if (this.X > pointt2?.X) { return 1; }
            else if (this.X < pointt2?.X) return -1;
            else return 0;

               
        }

        public object Clone()
        {
            return new Point_3D() 
            {
            X=this.X,
            Y=this.Y,
            Z=this.Z
          
            };
        }
    }
}
