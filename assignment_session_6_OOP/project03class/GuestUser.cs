using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_session_6_OOP.project03class
{
    internal class GuestUser : User
    {
      

        public override Discount? GetDiscount()
        {
            return null;
        }
    }
}
