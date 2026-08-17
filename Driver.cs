using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_04
{
    internal class Driver
    {
        private string driverId;
        private string fullName;
        private string phoneNumber;

        public Driver(string driverId, string fullName, string phoneNumber)
        {
            this.driverId = driverId;
            this.fullName = fullName;
            this.phoneNumber = phoneNumber;
        }

        public string DriverId
        {
            get { return driverId; }
            set { driverId = value; }
        }

        public string FullName
        {
            get { return fullName; }
            set { fullName = value; }
        }

        public string PhoneNumber
        {
            get { return phoneNumber; }
            set { phoneNumber = value; }
        }
    }
}
