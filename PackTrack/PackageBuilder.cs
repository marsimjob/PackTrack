using System;
using System.Collections.Generic;
using System.Text;

namespace PackTrack
{
    // Testar att ha med ett Builder Mönster för att bygga ett paket och inte anvädna variabler
    public class PackageBuilder
    {
        private int _id;
        private Status _status;
        private string _senderName;
        private string _receiverName;
        private DateTime _startDate;
        private DateTime _endDate;

        private List<IObserver> _observers = new List<IObserver>();

        public PackageBuilder SetId(int id)
        {
            _id = id;
            return this;
        }

        public PackageBuilder SetStatus(Status status)
        {
            _status = status;
            return this;
        }

        public PackageBuilder SetSenderName(string senderName)
        {
            _senderName = senderName;
            return this;
        }

        public PackageBuilder SetReceiverName(string receiverName)
        {
            _receiverName = receiverName;
            return this;
        }

        public PackageBuilder SetStartDate(DateTime startDate)
        {
            _startDate = startDate;
            return this;
        }

        public PackageBuilder SetEndDate(DateTime endDate)
        {
            _endDate = endDate;
            return this;
        }
        public PackageBuilder SetObservers(List<IObserver> observers)
        {
            _observers = observers;
            return this;
        }
        public Package Build()
        {
            Package package = new Package();
            package.SetId(_id);
            package.SetStatus(_status);
            package.SetSenderName(_senderName);
            package.SetReceiverName(_receiverName);
            package.SetObservers(_observers);
            return package;
        }
    }
}