using December2025QueueSytemEducation.SampleExample.ObserverDesignPattern;
using System;
using System.Collections.Generic;
using System.Text;

namespace December2025QueueSytemEducation.SampleExample
{
    internal class UserService(IUserRepository userRepository,UserSubject userSubject)
    {
        // 1 
        public void RegisterUser(User user)
        {

            // Observer Design Pattern
            // Mediator Design Pattern

           
            userRepository.Create(user);

            userSubject.Notify(user);
        }

    }
}
