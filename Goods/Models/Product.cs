using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Goods.Models
{
    internal class Product : Good
    {
        public DateTime ExpiritaionDate { get; set; }
        public double Amount { get; set; }
        public string Unit { get; set; }

        public override string GetInfo()
        {
            return base.GetInfo() + $"\nТермін придатності: {ExpiritaionDate:yyyy-MM-dd}\nКількість: {Amount} {Unit}";
        }
    }
}
