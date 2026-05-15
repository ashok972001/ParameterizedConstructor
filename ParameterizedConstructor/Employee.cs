//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace ParameterizedConstructor
//{
//    class Employee
//    {
//        int Eid;
//        string Ename;
//        double Esal;

//        public Employee() 
//        {
//            Eid = 1;
//            Ename = "ABC";
//            Esal = 25000;

//        }

//        public Employee(int eid, string ename, double esal)
//        {
//            Eid = eid;
//            Ename = ename;
//            Esal = esal;
//        }

//        public void DisplayEmployee()
//        {
//            Console.WriteLine("Employee Id is:" + Eid);
//            Console.WriteLine("Employee Name is:"+Ename);
//            Console.WriteLine("Employee Slary is:" + Esal);
//        }
//    }

//    internal class program
//    {
//        static void Main(string[] args)
//        {
//            Employee e = new Employee();
//            e.DisplayEmployee();
//            Employee emp = new Employee(102,"xyz",30000);
//            emp.DisplayEmployee();
//        }
//    }
//}
