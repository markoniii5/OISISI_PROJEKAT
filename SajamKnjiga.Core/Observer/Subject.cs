//Preuzeto sa vježbi: Termin 7 - MVC, primjer CRUDExample (Observer/Subject.cs)
using System;
using System.Collections.Generic;
using System.Text;

namespace SajamKnjiga.Core.Observer
{
    public class Subject
    {
        private List<IObserver> _observers;

        public Subject()
        {
            _observers = new List<IObserver>();
        }

        public void Subscribe(IObserver observer)
        {
            _observers.Add(observer);
        }

        public void Unsubscribe(IObserver observer)
        {
            _observers.Remove(observer);
        }

        public void NotifyObservers()
        {
            foreach (var observer in _observers)
            {
                observer.Update();
            }

        }
    }
}
