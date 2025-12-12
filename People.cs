using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PeopleProject
{
    internal class People
    {
        BindingList<int> eletkorok;

        public BindingList<int> Eletkorok { get => eletkorok; }

        public People()
        {
            eletkorok = new BindingList<int>();
        }

        public void UjSzemely(int eletkor)
        {
            if (eletkor < 0)
            {
                throw new ArgumentException("életkor érték nem lehet negatív");
            }
            eletkorok.Add(eletkor);
        }
        public double AtlagEletkor(int minEletkor, int maxEletkor)
        {
            if (eletkorok.Count == 0)
            {
                throw new InvalidOperationException("nincs személy a listában");
            }
            if (minEletkor < 0 || maxEletkor < 0 || minEletkor > maxEletkor)
            {
                throw new ArgumentException("érvénytelen min-max érték detektálva");
            }
            List<int> atlagnak = [];
            foreach (int item in eletkorok)
            {
                if (item >= minEletkor && item <= maxEletkor)
                {
                    atlagnak.Add(item);
                }
            }
            return atlagnak.Average();
        }
    }
}
