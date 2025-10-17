using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_session_6_OOP.project03class
{
    internal class FlatDiscount : Discount
    {
        public int fixedamount {  get; set; }
        public override decimal CalculateDiscount(decimal pri, int quan)
        {
            
            return fixedamount * Math.Min(quan, 1);
           
            
        }
        public FlatDiscount(int fix)
        {
            fixedamount =fix;
            Name = $"flatDis={fixedamount}";
        }
    }
}
