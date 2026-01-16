using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConstructorDemo
{
    internal class Student
    {
        // A Constructor is  a special method this is used to initialize the objects of a class
        // It is called when an instance of class is created
        // It has the same name as the class name

        public int id;
        public string name;
        public static string collage;
        //Default Constructor: The Purpose of Default Constructor is to initialize the data members with default values
        public Student()
        {
            id =0;
            name = null;
            Console.WriteLine("Default Constructor Called");
        }
        //Parameterized Constructor: The Purpose of Parameterized Constructor is to initialize the data members with user defined values
        public Student(int i, string n)
        {
            id = i;
            name = n;
            Console.WriteLine("Parameterized Constructor Called");
        }
        // Static Constructor: The Purpose of Static Constructor is to initialize the static data members of the class
        static Student()
        {
            collage = "GItam University";

        }
        //Copy Constructor: The Purpose of Copy Constructor is to initialize one object from another object
        public Student(Student s)
        {
            id = s.id;
            name = s.name;
            Console.WriteLine("Copy Constructor Called");
        }
        public void Display()
        {
            Console.WriteLine($"ID: {id}    Name : {name}     Collage: {collage}");
        }
    }
}
