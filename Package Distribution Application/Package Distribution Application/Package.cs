using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Package_Distribution_Application
{
    internal class Package
    {
        //fields
        private string _packageID;
        private string _destinationCity;
        private string _destinationState;
        //properties

        public string PackageID
        {
            get 
            { 
                return _packageID; 
            }
            set
            {
                _packageID = value;
            }

        }

        public string DestinationCity
        {
            get
            {
                return _destinationCity;
            }
            set 
            { 
                _destinationCity = value; 
            }
        }

        public string DestinationState
        {
            get
            {
                return _destinationState;
            }
            set
            { 
                if (value == "IL" || value == "MO" || value == "WI")
                {
                    _destinationState = value;
                }
                else
                {
                    _destinationState = "??";
                }
                 
            }
        }


        //methods

        //constructors
        
        public Package(string ID, string city, string state)
        {
            PackageID = ID;
            DestinationCity = city;
            DestinationState = state;
        }

    }
}
