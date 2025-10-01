using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assigment_1_OOP
{
    internal struct Point
    {
        public double X;
        public double Y;
        public double distance(double x ,double y) {
            double result;
            result = y-x;
            if (result < 0) { result *= -1 ; }
            return result;
        
        }
    }
}
