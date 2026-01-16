using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConstructorDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new Student(); // Default Constructor
            s1.Display();

            Student s2 = new Student(101, "RAM CHARAN"); // Parameterized Constructor
            s2.Display();

            Student s3 = new Student(s2); // Copy Constructor
            s3.Display();

        }
    }
}
