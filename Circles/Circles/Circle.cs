using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Circles
{
    internal class Circle
    {
        //backing fields

        private double radius;

        //properties

        public double Radius
        {
            get
            {
                return radius;
            }
            set
            {
                radius = value;
            }
        }
        public double Diameter
        {
            get
            {
                return Radius * 2;
            }
        }
        public double Area
        {
            get
            {
                return Math.PI * (Radius * Radius);
            }
        }
        public double Circumference
        {
            get
            {
                return 2 * Math.PI * Radius;
            }
        }
        //constructors

        public Circle(double r)
        {
            Radius = r;
        }

    }
}
