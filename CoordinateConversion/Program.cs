using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoordinateConversion
{
    internal class Program
    {
        public static string ConvertToDMS(double decimalDegree)
        {
            decimalDegree = Math.Abs(decimalDegree);//הערך המוחלט של המעלות
            int degress = (int)decimalDegree;
            double minutes = (decimalDegree - degress) * 60;
            double minutes2 = (int)minutes;
            double seconds = (minutes- minutes2)*60;
            return degress.ToString()+" "+ minutes2.ToString()+ " " + seconds.ToString();
        }

        static void Main(string[] args)
        {
        }
    }
}
}
