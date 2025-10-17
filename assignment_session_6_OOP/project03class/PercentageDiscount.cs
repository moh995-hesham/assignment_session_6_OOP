using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_session_6_OOP.project03class
{
    internal class PercentageDiscount : Discount
    {
        public decimal percentage {  get; set; }
        public override  decimal CalculateDiscount(decimal pri, int quan)
        {
            

            return pri * quan * (percentage / 100);

        }
        public PercentageDiscount() { }
      
    }
}
