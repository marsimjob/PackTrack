using System;
using System.Collections.Generic;
using System.Text;

namespace PackTrack
{
    public class CustomerDisplay: IObserver
    {
        public void Update(string packageId, string status, string message)
        {
         Console.Write("Kära användare, här kommer information om ert paket: ");
          Console.WriteLine("#"+packageId);
         Console.WriteLine("Status: "+status);
         Console.WriteLine(message);
        }
    }
}
