using Practical_02;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Practical_02
{

    class Employee
    {
        public int Employeeid;
        public string name;
        public int age;
        public int salary;

        public Employee() 
        {
            Console.WriteLine("\n******************************");
            Console.WriteLine("****   Employee Payroll   ****");
            Console.WriteLine("******************************\n");

        }


        public void Acceptdetails()
        {
            Console.WriteLine("\n************************************");
            Console.WriteLine("*****   Enter Employee Details  *****");
            Console.WriteLine("************************************\n");
            Console.WriteLine("\nEnter Employee Id : ");
            Employeeid = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("\nEnter Employee name : ");
            name = Console.ReadLine();

            Console.WriteLine("\nEnter Employee age : ");
            age = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("\nEnter Employee Basic salary : ");
            salary = Convert.ToInt32(Console.ReadLine());

        }

        public void Displaydetail()
        {
            Console.WriteLine("\n******************************");
            Console.WriteLine("****   Employee Details   ****");
            Console.WriteLine("******************************\n");
            Console.WriteLine("Employee Name : " + name);
            Console.WriteLine("Employee ID : " + Employeeid);
            Console.WriteLine("Employee Age : " + age);
            Console.WriteLine("Employee Basic salary : " + salary);
        }
        public virtual void calculatesalary()
        {
            Console.WriteLine("salary calculation : ");
        }


    }

    class FulltimeEmployee : Employee
    {
        public override void calculatesalary()
        {
            double hr = salary * 0.20;
            double DA = salary * 0.10;
            double netsalary = salary + hr + DA;

            Console.WriteLine("Employee Type : Full time");
            Console.WriteLine("Employee net salary : " + netsalary);
            

        }


        class Parttimeemployee : Employee
        {

            override public void calculatesalary()
            {
                Console.WriteLine("Employee Type : Part time");
                Console.WriteLine("Employee net salary : " + salary);

            }

        }


        public class Program
        {
            static void Main(string[] args)
            {

                int choice;

                Console.WriteLine("\nEnter Employee choice : ");
                Console.WriteLine("1. full time employee");
                Console.WriteLine("2. Part timme employee\n");
                choice = Convert.ToInt32(Console.ReadLine());

                Employee employee = null;

                if (choice == 1)
                {
                    employee = new FulltimeEmployee();
                }
                else if (choice == 2)
                {
                    employee = new Parttimeemployee();
                }
                else
                {
                    Console.WriteLine("Wrong choice");
                }

                employee.Acceptdetails();
                employee.Displaydetail();
                employee.calculatesalary();

                Console.ReadLine();
            }
        }
    }
}
