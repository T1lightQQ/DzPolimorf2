using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DzPolimorf2
{
    class Credit
    {
        private string _fio;
        private double _pay;
        private static double _rate = 0.2;

        public Credit(string fio, double pay)
        {
            _fio = fio;
            _pay = pay;
        }

        public string Info()
        {
            return $"ФИО: {_fio}, Платеж: {_pay}";
        }

        public double Pay()
        {
            return _pay;
        }

        public static double GetRate()
        {
            return _rate;
        }
    }
}
