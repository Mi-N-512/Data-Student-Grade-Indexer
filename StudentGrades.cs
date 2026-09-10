using System;
using System.Collections.Generic;

namespace StudentGrades
{
    

    internal class StudentGrades
    {
        private List<string> students = new List<string>();
        private Dictionary<string, List<int>> grades = new Dictionary<string, List<int>>();

        // Indexer definition
        public int this[string studentName, int gradeIndex]
        {
            get
            {
                if (!grades.ContainsKey(studentName))
                    throw new KeyNotFoundException("Student not found.");
                if (gradeIndex < 0 || gradeIndex >= grades[studentName].Count)
                    throw new IndexOutOfRangeException("Grade index out of bounds.");

                return grades[studentName][gradeIndex];
            }
            set
            {
                if (!grades.ContainsKey(studentName))
                    throw new KeyNotFoundException("Student not found.");
                if (gradeIndex < 0 || gradeIndex >= grades[studentName].Count)
                    throw new IndexOutOfRangeException("Grade index out of bounds.");

                grades[studentName][gradeIndex] = value;
            }
        }

        // Add a new student
        public void AddStudent(string studentName)
        {
            if (students.Contains(studentName))
                throw new ArgumentException("Student already exists.");

            students.Add(studentName);
            grades[studentName] = new List<int>();
        }

        // Add grades for a student
        public void AddGrade(string studentName, int grade)
        {
            if (!grades.ContainsKey(studentName))
                throw new KeyNotFoundException("Student not found.");

            grades[studentName].Add(grade);
        }

        // Get the average grade for a student
        public double GetAverageGrade(string studentName)
        {
            if (!grades.ContainsKey(studentName))
                throw new KeyNotFoundException("Student not found.");

            var studentGrades = grades[studentName];
            if (studentGrades.Count == 0)
                return 0;

            double sum = 0;
            foreach (var grade in studentGrades)
            {
                sum += grade;
            }
            return sum / studentGrades.Count;
        }
   

    
        public static void Main()
        {
            StudentGrades studentGrades = new StudentGrades();

            // Adding students
            studentGrades.AddStudent("Alice");
            studentGrades.AddStudent("Bob");

            // Adding grades
            studentGrades.AddGrade("Alice", 85);
            studentGrades.AddGrade("Alice", 90);
            studentGrades.AddGrade("Bob", 78);
            studentGrades.AddGrade("Bob", 82);

            // Accessing grades using indexer
            Console.WriteLine($"Alice's first grade: {studentGrades["Alice", 0]}"); // Output: 85
            Console.WriteLine($"Bob's second grade: {studentGrades["Bob", 1]}");   // Output: 82

            // Updating a grade
            studentGrades["Alice", 1] = 95;
            Console.WriteLine($"Alice's updated second grade: {studentGrades["Alice", 1]}"); // Output: 95

            // Getting average grades
            Console.WriteLine($"Alice's average grade: {studentGrades.GetAverageGrade("Alice")}"); // Output: 90
            Console.WriteLine($"Bob's average grade: {studentGrades.GetAverageGrade("Bob")}");     // Output: 80
        }

    }
}
