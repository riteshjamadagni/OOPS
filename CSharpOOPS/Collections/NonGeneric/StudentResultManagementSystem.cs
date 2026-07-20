using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS.Collections.NonGeneric
{
    class StudentResultManagementSystem
    {
        static int stdId=101, stdMarks;
        static string stdName, stdCourse, stdGrade;
        static void Main(string[] args)
        {
            Hashtable hashtable = new Hashtable();
            Console.WriteLine("===== STUDENT RESULT MANAGEMENT =====\r\n1. Add Student\r\n2. Display Students\r\n3. Search Student\r\n4. Update Marks\r\n5. Delete Student\r\n6. Top Scorer\r\n7. Students Above Marks\r\n8. Count Students\r\n9. Check Student Exists\r\n10. Result Summary\r\n11. Exit");
            Console.WriteLine("Enter your choice:");
            int choice = int.Parse(Console.ReadLine());

            do
            {
                switch (choice)
                {

                    case 1:
                        Console.WriteLine("Enter Student Name:");
                        stdName = Console.ReadLine();
                        Console.WriteLine("Enter Course:");
                        stdCourse = Console.ReadLine();
                        Console.WriteLine("Enter Marks:");
                        stdMarks = int.Parse(Console.ReadLine());
                        Console.WriteLine("Enter Grade:");
                        stdGrade = Console.ReadLine();

                        hashtable.Add(stdId, new { Name = stdName, Course = stdCourse, Marks = stdMarks, Grade = stdGrade });
                        stdId++;
                        break;

                    case 2:
                        Console.Write("Student Records");
                        Console.WriteLine(" (StudentId, Name, Course, Marks, Grade):");
                        foreach (var key in hashtable.Keys)
                        {
                            dynamic value = hashtable[key];
                            Console.WriteLine($"{key}, {value.Name}, {value.Course}, {value.Marks}, {value.Grade}");
                        }

                        break;

                    case 3:
                        Console.WriteLine("Enter Student ID to search:");
                        int searchId = int.Parse(Console.ReadLine());
                        if (hashtable.ContainsKey(searchId))
                        {
                            dynamic student = hashtable[searchId];
                            Console.WriteLine($"Student Found: ID={searchId}, Name={student.Name}, Course={student.Course}, Marks={student.Marks}, Grade={student.Grade}");
                        }
                        else
                        {
                            Console.WriteLine("Student not found.");
                        }
                        break;

                    case 4:
                        Console.WriteLine("Enter Student ID to update marks:");
                        int updateId = int.Parse(Console.ReadLine());
                        if (hashtable.ContainsKey(updateId))
                        {
                            Console.WriteLine("Enter new Marks:");
                            int newMarks = int.Parse(Console.ReadLine());
                            dynamic studentToUpdate = hashtable[updateId];
                            hashtable[updateId] = new { Name = studentToUpdate.Name, Course = studentToUpdate.Course, Marks = newMarks, Grade = studentToUpdate.Grade };
                            Console.WriteLine("Marks updated successfully.");
                        }
                        else
                        {
                            Console.WriteLine("Student not found.");
                        }
                        break;
                    case 5:
                        Console.WriteLine("Enter Student ID to delete:");
                        int deleteId = int.Parse(Console.ReadLine());
                        if (hashtable.ContainsKey(deleteId))
                        {
                            hashtable.Remove(deleteId);
                            Console.WriteLine("Student deleted successfully.");
                        }
                        else
                        {
                            Console.WriteLine("Student not found.");
                        }
                        break;

                    case 6:
                        int maxMarks = 0;
                        dynamic topStudent = null;
                        int topId = 0;

                        foreach (var key in hashtable.Keys)
                        {
                            dynamic student = hashtable[key];

                            if (student.Marks > maxMarks)
                            {
                                maxMarks = student.Marks;
                                topStudent = student;
                                topId = (int)key;
                            }
                        }

                        if (topStudent != null)
                        {
                            Console.WriteLine($"Top Scorer:");
                            Console.WriteLine($"ID={topId}, Name={topStudent.Name}, Course={topStudent.Course}, Marks={topStudent.Marks}, Grade={topStudent.Grade}");
                        }
                        break;

                    case 7:
                        Console.WriteLine("Enter Marks:");
                        int marks = int.Parse(Console.ReadLine());

                        foreach (var key in hashtable.Keys)
                        {
                            dynamic student = hashtable[key];

                            if (student.Marks > marks)
                            {
                                Console.WriteLine($"{key}, {student.Name}, {student.Course}, {student.Marks}, {student.Grade}");
                            }
                        }
                        break;

                    case 8:
                        Console.WriteLine($"Total Students = {hashtable.Count}");
                        break;

                    case 9:
                        Console.WriteLine("Enter Student ID:");
                        int id = int.Parse(Console.ReadLine());

                        if (hashtable.ContainsKey(id))
                        {
                            Console.WriteLine("Student Exists.");
                        }
                        else
                        {
                            Console.WriteLine("Student Does Not Exist.");
                        }
                        break;
                    case 10:
                        int totalMarks = 0;
                        int passCount = 0;
                        int failCount = 0;

                        foreach (var key in hashtable.Keys)
                        {
                            dynamic student = hashtable[key];

                            totalMarks += student.Marks;

                            if (student.Marks >= 35)
                                passCount++;
                            else
                                failCount++;
                        }

                        double average = 0;

                        if (hashtable.Count > 0)
                            average = (double)totalMarks / hashtable.Count;

                        Console.WriteLine($"Total Students : {hashtable.Count}");
                        Console.WriteLine($"Average Marks  : {average}");
                        Console.WriteLine($"Pass Students  : {passCount}");
                        Console.WriteLine($"Fail Students  : {failCount}");
                        break;


                }

                Console.WriteLine("Enter your choice:");
                choice = int.Parse(Console.ReadLine());

            } while (choice != 11);


        }
    }
}
