using System;
using System.Collections.Generic;
using System.Text;

namespace PackTrack
{
    public interface IObserver
    {
        void Update(string packageId, string status, string message);
    }
}
