using System;
using oop4;

namespace oop1
{
    internal class DeliveryCenter
    {
        private readonly Shipment[] _shipments = new Shipment[20];
        private int _count = 0;
        private string _centerName = "Main Center";

        public string CenterName
        {
            get => _centerName;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _centerName = value;
                }
            }
        }

        public DeliveryCenter()
        {
        }

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
        }

        public Shipment? this[int index]
        {
            get
            {
                if (index < 0 || index >= _count)
                    return null;

                return _shipments[index];
            }
            set
            {
                if (index >= 0 && index < _count && value != null)
                {
                    _shipments[index] = value;
                }
            }
        }

        public Shipment? this[string trackingCode]
        {
            get
            {
                if (string.IsNullOrWhiteSpace(trackingCode))
                    return null;

                for (int i = 0; i < _count; i++)
                {
                    if (_shipments[i].TrackingCode == trackingCode)
                        return _shipments[i];
                }

                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null || _count >= _shipments.Length)
                return false;

            _shipments[_count] = shipment;
            _count++;
            return true;
        }

        public bool RemoveShipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                return false;

            for (int i = 0; i < _count; i++)
            {
                if (_shipments[i].TrackingCode == trackingCode)
                {
                    for (int j = i; j < _count - 1; j++)
                    {
                        _shipments[j] = _shipments[j + 1];
                    }

                    _shipments[_count - 1] = null!;
                    _count--;
                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            for (int i = 0; i < _count; i++)
            {
                _shipments[i].PrintShipment();
                Console.WriteLine("------------------------------");
            }
        }

        public void PrintTrackingStatuses()
        {
            Console.WriteLine("\nTracking Status");
            for (int i = 0; i < _count; i++)
            {
                if (_shipments[i] is ITrackable trackable)
                {
                    Console.WriteLine(trackable.GetTrackingStatus());
                }
            }
        }

        public Driver Driver { get; set; }
    }
}
