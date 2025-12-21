using December2025QueueSytemEducation.SampleExample.ObserverDesignPattern;
using System;
using System.Collections.Generic;
using System.Text;

namespace December2025QueueSytemEducation.SampleExample
{
    internal interface IEmailService
    {
        void SendWelcomeEmail(User user);
    }

    public class EmailService : IEmailService,IUserObserver
    {
        public void Process(User user)
        {
            
            Console.WriteLine("Welcome email sent to user");
        }

        public void SendWelcomeEmail(User user)
        {
            throw new NotImplementedException();
        }
    }
}
