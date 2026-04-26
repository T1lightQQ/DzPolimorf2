using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DzPolimorf2
{
    class Abiturient
    {
        private string _fio;
        private double _avg;
        private int _ballself;
        private string _date;

        public Abiturient(string fio, double avg, int ballself, string date)
        {
            _fio = fio;
            _avg = avg;
            _ballself = ballself;
            _date = date;
        }

        public double Avg() { return _avg; }

        public string Info()
        {
            return $"ФИО: {_fio}, Ср.балл: {_avg}, Достижения: {_ballself}, Дата: {_date}";
        }

        public static bool operator >(Abiturient a, Abiturient b)
        {
            if (a._avg > b._avg) return true;
            if (a._avg == b._avg && a._ballself > b._ballself) return true;
            return false;
        }

        public static bool operator <(Abiturient a, Abiturient b)
        {
            if (a._avg < b._avg) return true;
            if (a._avg == b._avg && a._ballself < b._ballself) return true;
            return false;
        }
    }
}
