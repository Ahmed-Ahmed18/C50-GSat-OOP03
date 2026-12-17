using C50_GSat_OOP02;
using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSat_OOP03
{
    internal sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode) : base(trackingCode)
        {
        }
    }
}
