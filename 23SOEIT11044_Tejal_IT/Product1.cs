using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace _23SOEIT11044_Tejal_IT
{
    internal class Product1
    {

        



        class Student
        {
            public int RollNumber;
            public string Name;
            public int Semester;
            public double Subject1Marks, Subject2Marks, Subject3Marks;

            public Student(int rollNumber, string name, int semester, double subject1Marks, double subject2Marks, double subject3Marks)
            {
                RollNumber = rollNumber;
                Name = name;
                Semester = semester;
                Subject1Marks = subject1Marks;
                Subject2Marks = subject2Marks;
                Subject3Marks = subject3Marks;
            }

            public double CalculateAverage() => (Subject1Marks + Subject2Marks + Subject3Marks) / 3;
        }

        class Program
        {
            static void Main()
            {
                var student1 = new Student(1, "trushali", 2, 85.5, 78.0, 90.5);
                var student2 = new Student(2, "Amit", 3, 92.0, 88.5, 79.5);
                var student3 = new Student(3, "radha", 1, 75.0, 82.0, 70.5);

                DisplayStudentDetails(student1);
                DisplayStudentDetails(student2);
                DisplayStudentDetails(student3);
            }

            static void DisplayStudentDetails(Student student)
            {
                Console.WriteLine($"Roll Number: {student.RollNumber}");
                Console.WriteLine($"Name: {student.Name}");
                Console.WriteLine($"Semester: {student.Semester}");
                Console.WriteLine($"Subject 1 Marks: {student.Subject1Marks}");
                Console.WriteLine($"Subject 2 Marks: {student.Subject2Marks}");
                Console.WriteLine($"Subject 3 Marks: {student.Subject3Marks}");
                Console.WriteLine($"Average Marks: {student.CalculateAverage():F2}\n");
            }
        }
    }

}

