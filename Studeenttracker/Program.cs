using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Studenttracker
{
    
    {
        class student
        {
        public int StudentId { get; set; }
        public string FullName { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public string Department { get; set; }
        public double Score { get; set; }
        public string Email { get; set; }


     
    }
    }
}
// Program Class
class Program
{
    static void Main(string[] args)
    {
        List<Studenttracker> students = new List<Student>
            {
                new Student{StudentID=1, FullName="Joshua Shola", Age=20, Gender="Male", Department="Computer Science", Score=85, Email="john@gmail.com"},
                new Student{StudentID=2, FullName="Mariam John", Age=22, Gender="Female", Department="Business Admin", Score=74, Email="mary@gmail.com"},
                new Student{StudentID=3, FullName="Dola Bola", Age=19, Gender="Male", Department="Engineering", Score=49, Email="david@gmail.com"},
                new Student{StudentID=4, FullName="Sarah Wale", Age=23, Gender="Female", Department="Computer Science", Score=91, Email="sarah@gmail.com"},
                new Student{StudentID=5, FullName="Judy Jakim", Age=18, Gender="Male", Department="Accounting", Score=65, Email="james@gmail.com"},
                new Student{StudentID=6, FullName="Grace Tolu", Age=24, Gender="Female", Department="Business Admin", Score=88, Email="grace@gmail.com"},
                new Student{StudentID=7, FullName="Michael Lola", Age=21, Gender="Male", Department="Engineering", Score=77, Email="michael@gmail.com"},
                new Student{StudentID=8, FullName="Esther Pauk", Age=20, Gender="Female", Department="Computer Science", Score=45, Email="esther@gmail.com"},
                new Student{StudentID=9, FullName="Daniel Fola", Age=25, Gender="Male", Department="Accounting", Score=81, Email="daniel@gmail.com"},
                new Student{StudentID=10, FullName="Laide Goke", Age=19, Gender="Female", Department="Business Admin", Score=69, Email="linda@gmail.com"},
                new Student{StudentID=11, FullName="Peter Adams", Age=22, Gender="Male", Department="Engineering", Score=95, Email="peter@gmail.com"},
                new Student{StudentID=12, FullName="Sophia Hall", Age=18, Gender="Female", Department="Computer Science", Score=73, Email="sophia@gmail.com"},
                new Student{StudentID=13, FullName="Henry Scott", Age=24, Gender="Male", Department="Accounting", Score=58, Email="henry@gmail.com"},
                new Student{StudentID=14, FullName="Kolaa Kolade", Age=21, Gender="Female", Department="Engineering", Score=90, Email="olivia@gmail.com"},
                new Student{StudentID=15, FullName="Chris Evans", Age=23, Gender="Male", Department="Business Admin", Score=52, Email="chris@gmail.com"},
                new Student{StudentID=16, FullName="Nancy Walker", Age=20, Gender="Female", Department="Accounting", Score=39, Email="nancy@gmail.com"},
                new Student{StudentID=17, FullName="Brian Young", Age=26, Gender="Male", Department="Computer Science", Score=84, Email="brian@gmail.com"},
                new Student{StudentID=18, FullName="Rebecca Allen", Age=19, Gender="Female", Department="Engineering", Score=71, Email="rebecca@gmail.com"},
                new Student{StudentID=19, FullName="Samuel Baker", Age=22, Gender="Male", Department="Business Admin", Score=61, Email="samuel@gmail.com"},
                new Student{StudentID=20, FullName="Emma Harris", Age=25, Gender="Female", Department="Accounting", Score=98, Email="emma@gmail.com"}
            };
    }





    // 1. Display all students
    Console.WriteLine("===== ALL STUDENTS =====");
            foreach (var student in students)
            {
                Console.WriteLine($"{student.StudentID} | {student.FullName} | {student.Age} | {student.Gender} | {student.Department} | {student.Score} | {student.Email}");
            }

// 2. Display Full Name, Department, Score
Console.WriteLine("\n===== NAME, DEPARTMENT & SCORE =====");
students.Select(s => new { s.FullName, s.Department, s.Score })
        .ToList()
        .ForEach(s =>
        Console.WriteLine($"{s.FullName,-20} {s.Department,-20} {s.Score}"));

// 3. Students who scored 70 and above
Console.WriteLine("\n===== SCORE >= 70 =====");
students.Where(s => s.Score >= 70)
        .ToList()
        .ForEach(s =>
        Console.WriteLine($"{s.FullName} - {s.Score}"));

// 4. Students who scored below 50
Console.WriteLine("\n===== SCORE < 50 =====");
students.Where(s => s.Score < 50)
        .ToList()
        .ForEach(s =>
        Console.WriteLine($"{s.FullName} - {s.Score}"));

// 5. Order by score descending
Console.WriteLine("\n===== ORDER BY SCORE (DESCENDING) =====");
students.OrderByDescending(s => s.Score)
        .ToList()
        .ForEach(s =>
        Console.WriteLine($"{s.FullName} - {s.Score}"));

// 6. Order alphabetically by Full Name
Console.WriteLine("\n===== ORDER BY NAME =====");
students.OrderBy(s => s.FullName)
        .ToList()
        .ForEach(s =>
        Console.WriteLine($"{s.FullName}"));

// 7. Student with highest score
var highest = students.OrderByDescending(s => s.Score).First();
Console.WriteLine($"\nHighest Score: {highest.FullName} - {highest.Score}");

// 8. Student with lowest score
var lowest = students.OrderBy(s => s.Score).First();
Console.WriteLine($"Lowest Score: {lowest.FullName} - {lowest.Score}");

// 9. Average score
Console.WriteLine($"\nAverage Score: {students.Average(s => s.Score):F2}");

// 10. Total score
Console.WriteLine($"Total Score: {students.Sum(s => s.Score)}");

// 11. Total number of students
Console.WriteLine($"Total Students: {students.Count()}");

// 12. Count students in each department
Console.WriteLine("\n===== STUDENTS PER DEPARTMENT =====");
students.GroupBy(s => s.Department)
        .Select(g => new
        {
            Department = g.Key,
            Count = g.Count()
        })
        .ToList()
        .ForEach(g =>
        Console.WriteLine($"{g.Department}: {g.Count}"));

// 13. Students between ages 18 and 25
Console.WriteLine("\n===== STUDENTS AGED 18 - 25 =====");
students.Where(s => s.Age >= 18 && s.Age <= 25)
        .ToList()
        .ForEach(s =>
        Console.WriteLine($"{s.FullName} - Age {s.Age}"));

Console.WriteLine("\nPress any key to exit...");
Console.ReadKey();
        }
    }
}
}
