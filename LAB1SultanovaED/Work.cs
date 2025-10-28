using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace LAB1SultanovaED
{
    public class Work
    {
        public string Name { get; set; }           
        public decimal PriceRub { get; set; }      
        public string Manufacturer { get; set; }

        private decimal Rate { get; } = 0.011m;

        public Work(string name, decimal priceRub, string manufacturer)
        {
            Name = name;
            PriceRub = priceRub;
            Manufacturer = manufacturer;
        }

        public decimal RubToEur()
        {
            return Math.Round(PriceRub * Rate, 2);
        }

        public string GetInfo()
        {
            return $"Товар: {Name}, Цена: {PriceRub} руб. = {RubToEur()} €, Изготовитель: {Manufacturer}";
        }
    }
}


