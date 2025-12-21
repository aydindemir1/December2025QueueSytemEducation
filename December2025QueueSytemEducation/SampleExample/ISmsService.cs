using December2025QueueSytemEducation.SampleExample.ObserverDesignPattern;
using System;
using System.Collections.Generic;
using System.Text;

namespace December2025QueueSytemEducation.SampleExample
{
    internal interface ISmsService
    {
        void SendSms(string phoneNumber, string message);
    }

    public class SmsService : ISmsService,IUserObserver
    {
        public void Process(User user)
        {
            
            Console.WriteLine("SMS sent to user");
        }

        public void SendSms(string phoneNumber, string message)
        {
            throw new NotImplementedException();
        }
    }
}
