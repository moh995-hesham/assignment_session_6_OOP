using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_session_6_OOP.project03class
{
    internal abstract class Discount
    {
        
    public string? Name { get; set; }
        public abstract  decimal CalculateDiscount(decimal pri, int quan);
       
    }
}
