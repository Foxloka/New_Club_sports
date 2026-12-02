using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Club_sports
{
    public class Repozitories
    {
        public static List<Tarifs> tarifs = new List<Tarifs>()
        {
            new Tarifs(){
            Name= "Базовый",
            Price_month=3100,
            Count_vissits_month=8
            },
            new Tarifs()
            {
                Name="Стандартный",
                Price_month=4300,
                Count_vissits_month=12,
                Price_group=2000,
                Price_pool=2000,
                Price_sauna=900
            },
            new Tarifs()
            {
                Name="Премиум",
                Price_month=7100,
                Count_vissits_month=20,
                Price_group=3000,
                Price_pool=1700,
                Price_sauna=700
            },
        };
        public static List<Tarifs> Faforite_users_tarifs = new List<Tarifs>();
    }
}
