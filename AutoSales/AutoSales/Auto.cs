using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoSales
{
    internal class Auto
    {
        //fields
        private string _description;
        private double _cost;

        //properties

        public string Description
        {
            get
            {
                return _description;
            }
            set
            {
                _description = value;
            }
        }

        public double Cost
        {
            get
            {
                return _cost;
            }
            set
            {
                if ( value < 0 )
                {
                    value = 0;
                }
                else
                {
                    _cost = value;
                }
            }
        }

        public double ListPrice
        {
            get 
            { 
                return _cost * 1.1;
            }
        }

        public double Profit
        {
            get
            {
                return ListPrice - Cost;
            }
        }

        //methods

        //constuctors
        public Auto(string dscrptn, double cst)
        {
            Description = dscrptn;
            Cost = cst;
        }
    }
}
