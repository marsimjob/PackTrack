using System;
using System.Collections.Generic;
using System.Text;

namespace PackTrack
{
    public class WarehouseLogger : IObserver
    {
        public void Update(string packageId, string status, string message)
        {
            Console.WriteLine("#" + packageId);
            Console.WriteLine("Status: " + status);
            Console.WriteLine(message);
        }
    }
}
