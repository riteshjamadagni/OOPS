using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS.Collections.Generic
{
    class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Course { get; set; }
        public double Marks { get; set; }


    }
    class StudentManagement
    {
        static void Main(string[] args)
        {

            Console.WriteLine("===== Student Management System =====");
            List<Student> std = new List<Student>()
            {
                new Student{Id=101,Name="Amit",Course="CSE",Marks=85},
                new Student{Id=102,Name="Priya",Course="IT",Marks=92},
                new Student{Id=103,Name="Rahul",Course="CSE",Marks=78},
                new Student{Id=104,Name="Sneha",Course="ECE",Marks=88},
                new Student{Id=105,Name="Rohan",Course="IT",Marks=65},
                new Student{Id=106,Name="Pooja",Course="CSE",Marks=95},
                new Student{Id=107,Name="Karan",Course="ECE",Marks=72},
                new Student{Id=108,Name="Neha",Course="IT",Marks=81},
                new Student{Id=109,Name="Vikas",Course="CSE",Marks=76},
                new Student{Id=110,Name="Anjali",Course="ECE",Marks=89}
            };
            Dictionary<string, List<Student>> dict = new Dictionary<string, List<Student>>();
            Console.WriteLine("1.Add Student \n2.Display All Students \n3.Find Topper Student \n4.Students whose marks Greater than 75% " +
                "\n5.Sort Students by Marks(Descending) \n6.Group of Same Courses Students \n7.Count Student in Each Course " +
                "\n8.Search Student By Id \n9.Update Marks of Student \n10.Remove a Student from List.\n11.Exit");
            int choice = 0;


            do
            {
                switch (choice)
                {
                    case 1:
                        Student s = new Student();
                        Console.WriteLine("Enter Student ID:");
                        s.Id = int.Parse(Console.ReadLine());
                        Console.WriteLine("Enter Student Name:");
                        s.Name = Console.ReadLine();
                        Console.WriteLine("Enter Student Course:");
                        s.Course = Console.ReadLine();
                        Console.WriteLine("Enter Student Marks:");
                        s.Marks = double.Parse(Console.ReadLine());
                        std.Add(s);
                        break;
                    case 2:
                        Console.WriteLine($"All Student Records\n(Student ID,Student Name, Course, Marks):");
                        foreach (var student in std)
                        {
                            Console.WriteLine($"{student.Id}, {student.Name}, {student.Course}, {student.Marks}");
                        }
                        break;
                    case 3:
                        Student topper = std[0];
                        foreach (var student in std)
                        {
                            if (student.Marks > topper.Marks)
                            {
                                topper = student;
                            }
                        }

                        Console.WriteLine($"Topper Student:\n{topper.Id}, {topper.Name}, {topper.Course}, {topper.Marks}");

                        break;
                    case 4:
                        Console.WriteLine("Students with marks greater than 75%:");
                        foreach (var student in std)
                        {
                            if (student.Marks > 75)
                            {
                                Console.WriteLine($"{student.Id}, {student.Name}, {student.Course}, {student.Marks}");
                            }
                        }
                        break;

                    case 5:
                        List<Student> temp = std;
                        temp.Sort((s1, s2) => s2.Marks.CompareTo(s1.Marks));
                        Console.WriteLine("Students sorted by marks (Descending):");
                        foreach (var student in temp)
                        {
                            Console.WriteLine($"{student.Id}, {student.Name}, {student.Course}, {student.Marks}");
                        }

                        break;
                    case 6:
                        foreach (Student student in std)
                        {
                            if (!dict.ContainsKey(student.Course))
                            {
                                dict[student.Course] = new List<Student>();
                            }

                            dict[student.Course].Add(student);
                        }

                        Console.WriteLine("Students grouped by course:");
                        foreach (var course in dict)
                        {
                            Console.WriteLine($"Course: {course.Key}");
                            foreach (var student in course.Value)
                            {
                                Console.WriteLine($"{student.Id}, {student.Name}, {student.Course}, {student.Marks}");
                            }
                            Console.WriteLine();
                        }
                        break;

                    case 7:
                        Console.WriteLine("Count of students in each course:");
                        foreach (var course in dict)
                        {
                            Console.WriteLine($"Course: {course.Key}, Count: {course.Value.Count}");
                        }
                        break;

                    case 8:
                        Console.WriteLine("Enter Student ID to search:");
                        int searchId = int.Parse(Console.ReadLine());
                        foreach (var student in std)
                        {
                            if (student.Id == searchId)
                            {
                                Console.WriteLine($"Student Found:\n{student.Id}, {student.Name}, {student.Course}, {student.Marks}");
                                break;
                            }
                        }
                        break;

                    case 9:
                        Console.WriteLine("Enter Student ID to update marks:");
                        int updateId = int.Parse(Console.ReadLine());
                        foreach (var student in std)
                        {
                            if (student.Id == updateId)
                            {
                                Console.WriteLine("Enter new marks:");
                                student.Marks = double.Parse(Console.ReadLine());
                                Console.WriteLine("Marks updated successfully.");
                                break;
                            }
                        }
                        break;

                    case 10:
                        Console.WriteLine("Enter Student Id to remove:");
                        int removeId = int.Parse(Console.ReadLine());

                        foreach (var student in std)
                        {
                            if (student.Id == removeId)
                            {
                                std.Remove(student);
                                Console.WriteLine("Student removed successfully.");
                                break;
                            }

                        }
                        break;



                }
                Console.WriteLine("Enter your choice: ");
                choice = int.Parse(Console.ReadLine());

            } while (choice != 11);




        }
    }
}
