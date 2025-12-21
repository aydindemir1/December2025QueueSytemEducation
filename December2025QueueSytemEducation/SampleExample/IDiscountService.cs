using December2025QueueSytemEducation.SampleExample.ObserverDesignPattern;
using System;
using System.Collections.Generic;
using System.Text;

namespace December2025QueueSytemEducation.SampleExample
{
    internal interface IDiscountService
    {
        decimal ApplyDiscount(int userId, decimal amount, string discountCode);
    }

    public class DiscountService : IDiscountService,IUserObserver
    {
        public decimal ApplyDiscount(int userId, decimal amount, string discountCode)
        {
            throw new NotImplementedException();
        }

        public void Process(User user)
        {
            Console.WriteLine("Discount applied to user");
        }
    }
}
