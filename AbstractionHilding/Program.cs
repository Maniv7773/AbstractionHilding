using System;
using System.Collections.Generic;
using System.Data.Odbc;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractionHilding
{
    internal class Program
    {
        class Employee
        {
            int sid;
            string sname;
            string designation;
            double ssal;
            internal Employee(int sid, string sname, string designation, double ssal)
            {
                this.sid = sid;
                this.sname = sname;
                this.designation = designation;
                this.ssal = ssal;
                Console.WriteLine("Employee Id is : " + sid);
                Console.WriteLine("Employee Name is : " + sname);
                Console.WriteLine("Employee Desgination is : " + designation);
                Console.WriteLine("Employee Salary is : " + ssal);
            }
            internal void Hike()
            {
                double insal= ssal* 0.1;
                insal = insal+ssal;
                ssal = insal;

                Console.WriteLine("Updated Salary : "+ssal);
            }
        }
        static void Main(string[] args)
        {
            Employee emp = new Employee(1001, "vinay", "software", 70000);
           // emp.Hike();
        }
    }
}
