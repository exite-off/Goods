using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Goods.Models
{
    public class Good
    {
        public decimal Price { get; set; }
        public string OriginCountry { get; set; }
        public string Name { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string Description { get; set; }

        public virtual string GetInfo()
        {
            return $"Ім'я: {Name}, Ціна: {Price:C}\nКраїна походження: {OriginCountry}\nОпис: {Description}\nДата випуску: {ReleaseDate:yyyy-MM-dd}";
        }
    }
}
