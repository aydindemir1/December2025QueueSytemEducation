using System;
using System.Collections.Generic;
using System.Text;

namespace RabbitMQExample.Producer
{
    internal class UserService
    {
        public void Create()
        {

            // create user


            //At - Most - Once

            // send message  to queue ( Ack=no,Retry=no)


            //At-Least-Once (En Az 1 Kez) 3 times retry
            // / send message  to queue ( Ack=yes,Retry=yes)
            //Exactly-Once (Tam 1 Kez)
            // 
            int maxretryCount = 3;
            int retryCount = 0;
            // write while retry ( count,time )

            while (maxretryCount > retryCount)
            {

                try
                {
                    // send message to queue
                    // wait ack from rabbitmq server
                    // if ack received break the loop
                    break;
                }
                catch (Exception ex)
                {
                    retryCount++;
                    // log exception
                    if (retryCount == maxretryCount)
                    {
                        throw new Exception("");
                        // log max retry reached
                    }

                }
            }



        }
    }
}
