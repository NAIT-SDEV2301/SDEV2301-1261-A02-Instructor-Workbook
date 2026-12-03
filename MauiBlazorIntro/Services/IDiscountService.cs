using System;
using System.Collections.Generic;
using System.Text;

namespace MauiBlazorIntro.Services
{
    public interface IDiscountService
    {
        decimal ApplyDiscount(decimal price);
    }
}
