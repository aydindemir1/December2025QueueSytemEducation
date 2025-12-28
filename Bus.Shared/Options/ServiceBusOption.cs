using System;
using System.Collections.Generic;
using System.Text;

namespace Bus.Shared.Options
{
    public class ServiceBusOption
    {
        public required string RabbitMqConnectionString { get; set; }
    }
}
