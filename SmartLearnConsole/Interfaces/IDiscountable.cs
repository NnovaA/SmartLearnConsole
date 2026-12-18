using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLearnConsole.Interfaces
{
    public interface IDiscountable
    {
        public decimal ApplyDiscount(decimal percentage);
    }
}
