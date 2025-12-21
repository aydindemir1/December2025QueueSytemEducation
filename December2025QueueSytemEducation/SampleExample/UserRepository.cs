using System;
using System.Collections.Generic;
using System.Text;

namespace December2025QueueSytemEducation.SampleExample
{
    public class User
    {

        public int Id { get; set; }
        public required string Email { get; set; }
        public required string PhoneNumber { get; set; }
        
    };
    internal interface IUserRepository
    {
        void Create(User user);
    }

    public class UserRepository : IUserRepository
    {
        public void Create(User user)
        {
            // Code to save user to database
            Console.WriteLine("User created with Email: " + user.Email);
        }
    }
}
