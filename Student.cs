using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkshopWeek4
{
    internal class Student
    {
        public string firstname;
        public string lastname;
        public int age;

        // Static Field
        public static string CollageName = "IIC";

        // Constructor
        public Student(string firstname, string lastname, int age)
        {
            // Instance Fields Initialization
            this.firstname = firstname;
            this.lastname = lastname;
            this.age = age;
        }

    }
}
