using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DzPolimorf2
{
    static class Postuplenie
    {
        private static double _score = 4.5;

        public static bool Check(Abiturient a)
        {
            return a.Avg() >= _score;
        }
    }
}
