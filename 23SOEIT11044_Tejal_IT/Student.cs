using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _23SOEIT11044_Tejal_IT
{
    
        class Student
        {
            public int RollNumber { get; set; }
            public string Name { get; set; }
            public string Semester { get; set; }
            public double Subject1Marks { get; set; }
            public double Subject2Marks { get; set; }
            public double Subject3Marks { get; set; }

            // Constructor to initialize student details
            public Student(int rollNumber, string name, string semester, double subject1Marks, double subject2Marks, double subject3Marks)
            {
                RollNumber = rollNumber;
                Name = name;
                Semester = semester;
                Subject1Marks = subject1Marks;
                Subject2Marks = subject2Marks;
                Subject3Marks = subject3Marks;
            }

            // Method to calculate average marks
            public double CalculateAverage()
            {
                return (Subject1Marks + Subject2Marks + Subject3Marks) / 3.0;
            }

            // Method to display student details
            public void DisplayStudentDetails()
            {
                Console.WriteLine($"Roll Number: {RollNumber}");
                Console.WriteLine($"Name: {Name}");
                Console.WriteLine($"Semester: {Semester}");
                Console.WriteLine($"Marks in Subject 1: {Subject1Marks}");
                Console.WriteLine($"Marks in Subject 2: {Subject2Marks}");
                Console.WriteLine($"Marks in Subject 3: {Subject3Marks}");
                Console.WriteLine($"Average Marks: {CalculateAverage():F2}");
                Console.WriteLine("-------------------------------");
            }
        }

        // StudentDemo class to manage and display student details
        class StudentDemo
        {
            static void Main(string[] args)
            {
                // Creating three Student objects with sample data
                Student student1 = new Student(101, "John Doe", "Semester 1", 85, 90, 88);
                Student student2 = new Student(102, "Jane Smith", "Semester 2", 78, 82, 80);
                Student student3 = new Student(103, "Sam Brown", "Semester 3", 92, 95, 94);

                // Display details of each student
                student1.DisplayStudentDetails();
                student2.DisplayStudentDetails();
                student3.DisplayStudentDetails();
            }
        }
    }

