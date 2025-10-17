using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_session_6_OOP.project03class
{
    internal abstract class User 

    {
        public string? UserName {  get; set; }

        public abstract Discount? GetDiscount();
       
        public override string ToString()
        {
            return $"use {UserName}";
        }
    }
}
