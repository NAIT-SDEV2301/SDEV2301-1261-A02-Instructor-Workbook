using System;
using System.Collections.Generic;
using System.Text;

namespace MauiBlazorIntro.Services
{
    public class SimpleDiscountService
        : IDiscountService
    {
        private const decimal DiscountRate = 0.10m;
        public decimal ApplyDiscount(decimal price)
        {
            return price * (1 - DiscountRate);
        }
    }
}
