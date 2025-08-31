using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealTimeExampleAbstract
{
    abstract class Customer
    {
        internal void AboutInfo()
        {
            Console.WriteLine("Electricity department information");
        }
        internal abstract void CalculateBill(int units);
    }
    class IndustrialCustomer : Customer
    {
        internal override void CalculateBill(int units)
        {
           
            Console.WriteLine("Industrial customer bill is: " + (units * 7));
        }
    }
    class CommercialCustomer : Customer
    {
        internal override void CalculateBill(int units)
        {
            Console.WriteLine("Commercial customer bill is: " + (units * 5));
        }
    }
    class DomesticCustomer : Customer
    {
        internal override void CalculateBill(int units)
        {
            Console.WriteLine("Domestic customer bill is: " + (units * 3));
        }
    }
    class AgriculturalCustomer : Customer
    {
        internal override void CalculateBill(int units)
        {
            Console.WriteLine("Agricultural customer bill is: " + (units * 0));
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Customer cust=new IndustrialCustomer();
            cust.AboutInfo();
            cust.CalculateBill(100);
            cust = new CommercialCustomer();
            cust.AboutInfo();
            cust.CalculateBill(100);
           // cust.AboutInfo();
            cust = new DomesticCustomer();
            cust.AboutInfo();
            cust.CalculateBill(100);
           // cust.AboutInfo();
            cust = new AgriculturalCustomer();
            cust.AboutInfo();
            cust.CalculateBill(100);


        }
    }
}
