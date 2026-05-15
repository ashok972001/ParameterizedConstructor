using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParameterizedConstructor
{
    class Student
    {
        int Sid;
        string Sname;
        double Sfee;


        public Student()
        {
            Sid = 21;
            Sname = "Ashok";
            Sfee = 56000;
        }

        public Student(int sid, string sname, double sfee)
        {
            Sid = sid;
            Sname = sname;
            Sfee = sfee;
        }

        public void DisplayStudent()
        {
            Console.WriteLine("Student Id is:" + Sid);
            Console.WriteLine("Student Name is:" + Sname);
            Console.WriteLine("Student Fee is:" + Sfee);
        }
    }

    internal class student
    {
        static void Main(string[] args)
        {
            Student s = new Student();
            s.DisplayStudent();
            Student stud = new Student(22,"sai",30000);
            stud.DisplayStudent();
        }
    }
}
