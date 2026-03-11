using System;
using System.Collections.Generic;
using System.Text;

namespace PackTrack
{
    internal class AdminAudit : IObserver
    {
        public void Update(string packageId, string status, string message)
        {
            Console.Write("Information om paket för administrativ hantering: ");
            Console.WriteLine("#" + packageId);
            Console.WriteLine("Status: " + status);
            Console.WriteLine(message);
        }
    }
}
