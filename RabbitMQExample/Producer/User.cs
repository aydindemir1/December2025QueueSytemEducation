using System;
using System.Collections.Generic;
using System.Text;

namespace RabbitMQExample.Producer
{
    public class User
    {
        public int Id { get; set; }
        public required string Email { get; set; }

        public required string PhoneNumber { get; set; }
    }
}
