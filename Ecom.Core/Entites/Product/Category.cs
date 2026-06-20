using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Core.Entites.Product
{
    public class Category:BaseEntity<int>
    {
        public string Name { get; set; }
        public string Desceiption { get; set; }
        public ICollection<Product> products { get; set; } = new HashSet<Product>();
    }
}
