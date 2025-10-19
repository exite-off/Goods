using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Goods.Models
{
    internal class Book : Good
    {
        public int PageCount { get; set; }
        public string Publisher { get; set; }
        public List<string> Authors { get; set; }

        public override string GetInfo()
        {
            string authors = (Authors != null && Authors.Count > 0) ? string.Join(", ", Authors) : "Невідомий";
            return base.GetInfo() + $"\nВидавництво: {Publisher}\nКількість сторінок: {PageCount}\nАвтори: {authors}";
        }
    }
}
