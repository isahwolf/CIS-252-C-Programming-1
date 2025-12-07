using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmployeeApp
    //EmployeeApp, by Isaiah Wolf
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Employee emp;

        int E;

        List<Employee> employees = new List<Employee>() {

                new Employee("Tom", "Thompson", 1100),
                new Employee("Pete", "Peterson", 1188),
                new Employee("Georgia", "Kennedy", 1320),
                new Employee("Meredith", "Jones", 1795),
                new Employee("Jean", "Cummings", 1716),
                new Employee("Michael", "Robbins", 1200),
                new Employee("Polly", "Marks", 1520)
        };
        private void Form1_Load(object sender, EventArgs e)
        {
            E = 0;
            DisplayEmployees();
            UpdateTotalLabel();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void firstButton_Click(object sender, EventArgs e)
        {
            E = 0;
            DisplayEmployees();
            UpdateTotalLabel();
        }

        private void previousButton_Click(object sender, EventArgs e)
        {
            E -= 1;
            DisplayEmployees();
            UpdateTotalLabel();
        }

        private void nextButton_Click(object sender, EventArgs e)
        {
            E += 1;
            DisplayEmployees();
            UpdateTotalLabel();
        }

        private void lastButton_Click(object sender, EventArgs e)
        {
            E = employees.Count() - 1;
            DisplayEmployees();
            UpdateTotalLabel();
        }
        void DisplayEmployees()
        {
            emp = employees[E];
            countLabel.Text = employees.Count().ToString();
            nameLabel.Text = emp.FullName;
            monthlyLabel.Text = emp.MonthlySalary.ToString("c");
            annualLabel.Text = emp.AnnualSalary.ToString("c");

            if (E >= employees.Count() - 1)
            {
                nextButton.Enabled = false;
                lastButton.Enabled = false;
            }
            else
            {
                nextButton.Enabled = true;
                lastButton.Enabled = true;
            }

            if (E <= 0)
            {
                firstButton.Enabled = false;
                previousButton.Enabled = false;
            }
            else
            {
                firstButton.Enabled = true;
                previousButton.Enabled = true;
            }
        }

        private void raiseButton_Click(object sender, EventArgs e)
        {
            emp.RaisePay();
            DisplayEmployees();
            UpdateTotalLabel();
        }
        
        void UpdateTotalLabel()
        {
            double totalSalary = 0;
            foreach (Employee emp in employees)
            {
                totalSalary += emp.AnnualSalary;
            }
            totalLabel.Text = totalSalary.ToString("c");
        }
    }
}
