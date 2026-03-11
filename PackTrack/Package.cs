using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace PackTrack
{
    public enum Status
    {
        BEHANDLAS,
        PÅVÄG,
        FRAMME
    }

    public class Package
    {
        private int _id;
        private Status _status;
        private string _senderName;
        private string _receiverName;

        public DateTime startDate;
        public DateTime endDate;

        private List<IObserver> _observers = new List<IObserver>();

        public Package()
        { }

        internal void SetId(int id) => _id = id;
        internal void SetStatus(Status status) => _status = status;
        internal void SetSenderName(string name) => _senderName = name;
        internal void SetReceiverName(string name) => _receiverName = name;
        internal void SetObservers(List<IObserver> observers) => _observers.AddRange(observers);

        public string GetPackageId() => _id.ToString();
        public string GetSenderName() => _senderName;
        public string GetReceiverName() => _receiverName;
        public string GetStatus() => _status.ToString();
        public void PackageDelivered()
        {
            SetStatus(Status.FRAMME);
            foreach (IObserver ob in _observers)
            {
                ob.Update(GetPackageId(), GetStatus(), $"Paketet har blivit levererat till {GetReceiverName()}");
            }
        }
        public void PackageSent()
        {
            SetStatus(Status.PÅVÄG);
            foreach (IObserver ob in _observers)
            {
                ob.Update(GetPackageId(), GetStatus(), $"Paketet har skickats och är på väg till {GetReceiverName()}");
            }
        }
        public void PackageInProcess()
        {
            SetStatus(Status.BEHANDLAS);
            foreach (IObserver ob in _observers)
            {
                ob.Update(GetPackageId(), GetStatus(), $"Paketet behandlas och förbereds för leverans till {GetReceiverName()}");
            }
        }
    }
}