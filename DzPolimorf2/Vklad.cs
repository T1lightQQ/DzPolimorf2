using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DzPolimorf2
{
    class Vklad
    {
        private string _fio;
        private double _sum;
        private static double _rate = 0.1;

        public Vklad(string fio, double sum)
        {
            _fio = fio;
            _sum = sum;
        }

        public string Info()
        {
            return $"ФИО: {_fio}, Сумма: {_sum}";
        }

        public static Vklad operator ++(Vklad v)
        {
            v._sum += v._sum * _rate;
            return v;
        }

        public static double GetRate()
        {
            return _rate;
        }

        public static Vklad operator -(Vklad v, Credit c)
        {
            return new Vklad(v._fio, v._sum - c.Pay());
        }
    }
}
