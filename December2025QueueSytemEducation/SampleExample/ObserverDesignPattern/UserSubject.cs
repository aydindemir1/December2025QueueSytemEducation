using December2025QueueSytemEducation.SampleExample;
using System;
using System.Collections.Generic;
using System.Text;

namespace December2025QueueSytemEducation.SampleExample.ObserverDesignPattern
{

    internal interface IUserObserver
    {
        void Process(User user);
    }

    internal class UserSubject
    {
        private readonly List<IUserObserver> _observers = new List<IUserObserver>();
        internal void RegisterObserver(IUserObserver observer)
        {
            _observers.Add(observer);
        }

        internal void UnregisterObserver(IUserObserver observer)
        {
            _observers.Remove(observer);
        }
        internal void Notify(User user)
        {
            
            foreach (var observer in _observers)
            {
                observer.Process(user);
            }
        }
    }
}
