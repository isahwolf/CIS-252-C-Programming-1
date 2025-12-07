using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeApp
{
    internal class Employee
    {
        //fields

        private string _lastName; 
        private string _firstName;
        private double _monthlySalary;
        private double _annualSalary;

        //properites

        public string EmployeeLastName
        {
            get
            {
                return _lastName;
            }
            set
            {
                _lastName = value;
            }
        }

        public string EmployeeFirstName
        {
            get
            {
                return _firstName;
            }
            set
            {
                _firstName = value;
            }
        }


        public string FullName
        {
            get
            {
                return _firstName + " " + _lastName;
            }
        }

        public double MonthlySalary
        {
            get
            {
                return _monthlySalary;
            }
            set 
            {
                if(value > 0)
                {
                    _monthlySalary = value;
                }
                else
                {
                    _monthlySalary = 0;
                }
            }
        }       
        public double AnnualSalary
        {
            get
            {
                return _annualSalary;
            }
        }


        //methods
        public void RaisePay()
        {
            double raiseAmount = _monthlySalary * 0.10;
            _monthlySalary += raiseAmount;
            _annualSalary = _monthlySalary * 12;
        }

        //constructors

        public Employee(string first, string last,  double monthlySalary)
        {
            EmployeeFirstName = first;
            EmployeeLastName = last;
            MonthlySalary = monthlySalary;
            _annualSalary = _monthlySalary * 12;
        }
    }
}
