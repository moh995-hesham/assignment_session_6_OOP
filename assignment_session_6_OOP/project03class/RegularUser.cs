using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace assignment_session_6_OOP.project03class
{
    internal class RegularUser : User
    {
        public int pr {  get; set; }
        public int qe {  get; set; }
       

        public override Discount? GetDiscount()
        {
            PercentageDiscount s =new PercentageDiscount();

            s.CalculateDiscount(pr, qe);
            return s ;
            
            
            
        }
        public override string ToString()
        {
            return $"use {UserName} dis={GetDiscount()}";
        }
    }
}
