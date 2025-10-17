using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_session_6_OOP.project03class
{
    internal class BuyOneGetOneDiscount : Discount
    {
        public override decimal CalculateDiscount(decimal pri, int quan)
        {
         
            if (quan > 1)

            {
               return (pri / 2) * (quan / 2);
               
            }
            else return 0;
            
        }
        public BuyOneGetOneDiscount()
        {
            Name = "BuyOneGetOneDiscount";
        }
    }
}
