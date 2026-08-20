using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student_Management
{
    using System;

    public class Student
    {
        private string name;
        private double score;
        private static int totalStudents = 0;

        public Student(string name, double score)
        {
            this.name = name;
            this.score = score;
            totalStudents++;
        }

        // TODO: write instance methods here
        public string GetName()
        {
            return name;
        }
        public double GetScore()
        {
            return score;
        }
        public bool IsPassed()
        {
            return score >= 5.0;
        }
        public string GetClassification()
        {
            if (score >= 8.0)
            {
                return "Excellent";
            }
            else if (score >= 6.5)
            {
                return "Good";
            }
            else if (score >= 5.0)
            {
                return "Average";
            }
            else
            {
                return "Weak";
            }
        }

        // TODO: write static methods here
        public static int GetTotalStudents()
        {
            return totalStudents;
        }
        public static Student FindTopStudent(Student[] students)
        {
            if (students == null || students.Length == 0)
            {
                return null;
            }
            Student topStudent = students[0];
            foreach (Student student in students)
            {
                if (student.score > topStudent.score)
                {
                    topStudent = student;
                }
            }
            return topStudent;
        }
        public static double CalculateAverageScore(Student[] students)
        {
            if (students == null || students.Length == 0)
            {
                return 0.0;
            }
            double totalScore = 0.0;
            foreach (Student student in students)
            {
                totalScore += student.score;
            }
            return totalScore / students.Length;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // TODO: create array of Student objects

            var students = new Student[] 
            {
                new Student("Nguyen An Ninh", 8.5),
                new Student("Huyen Manh Nga", 7.0),
                new Student("Hoang Khai Quan", 9.5),
                new Student("Nguyen Gia Thinh", 6.0),
                new Student("Nguyen Van Ac", 4.5)
            };

            // TODO: call static and instance methods as required

            int totalStudents = Student.GetTotalStudents();
            Console.WriteLine("Total number of students: " + totalStudents);

            Console.WriteLine("List of students: ");
            foreach (Student student in students)
            {
                Console.WriteLine("- {0}: {1} (Pass: {2})", student.GetName(), student.GetClassification(), student.IsPassed());
            }
            
            Console.WriteLine("Top student: {0} with score {1}", Student.FindTopStudent(students).GetName(), Student.FindTopStudent(students).GetScore());
            Console.WriteLine("Class average score: " + Student.CalculateAverageScore(students));

        }
    }

}
