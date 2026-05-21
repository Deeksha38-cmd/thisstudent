using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace thisstudent
{
    class Student
    {
        int stuid;
        string sname;
        string dept;
        public Student(int stuid, string sname, string dept)
        {
            this.stuid = stuid;
            this.sname = sname;
            this.dept = dept;
        }
        public void studentDetails()
        {
            Console.WriteLine("Student id is: " + stuid);
            Console.WriteLine("Student name is: " + sname);
            Console.WriteLine("Student dept is: " + dept);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Student obj = new Student(101, "Meera", "EEE");
            obj.studentDetails();
            Student objc = new Student(102, "Harsha", "ECE");
            objc.studentDetails();
            Student objs = new Student(103, "Zaina", "MECH");
            objs.studentDetails();
        }
    }
}
