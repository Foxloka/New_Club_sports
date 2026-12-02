using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Club_sports
{
    public class Tarifs
    {
        public int Price_month { get; set; }
        public int Count_vissits_month { get; set; }
        public int? Price_group { get; set; }
        public int? Price_pool { get; set; }
        public int? Price_sauna { get; set; }
        public int Full_price
        {
            get
            {
                int sum = 0;
                sum += Price_month;
                sum += Price_group ?? 0;
                sum += Price_pool ?? 0;
                sum += Price_sauna ?? 0;
                return sum;
            }
        }
        public string Name { get; set; }
        public override string ToString()
        {
            return $"{Name}\t {Price_month}\t {Count_vissits_month}\t {Price_group}\t {Price_pool}\t {Price_sauna}\t {Full_price}\t";
        }
    }
}
