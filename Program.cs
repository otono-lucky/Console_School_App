using ConsoleApp3.Services;
using ConsoleApp3.Models;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var studentService = new StudentService();
            var teacherService = new TeacherService();
            var classroomService = new ClassroomService();
            var subjectService = new SubjectService();

            while (true)
            {
                Console.WriteLine("\n=== School Management System ===");
                Console.WriteLine("1. Manage Students");
                Console.WriteLine("2. Manage Teachers");
                Console.WriteLine("3. Manage Classrooms");
                Console.WriteLine("4. Manage Subjects");
                Console.WriteLine("5. Show Teacher-Classroom-Students Table");
                Console.WriteLine("0. Exit");
                Console.Write("Select option: ");

                var choice = Console.ReadLine();

                if (choice == "1")
                {
                    ManageStudents(studentService);
                }
                else if (choice == "2")
                {
                    ManageTeachers(teacherService);
                }
                else if (choice == "3")
                {
                    ManageClassrooms(classroomService);
                }
                else if (choice == "4")
                {
                    ManageSubjects(subjectService);
                }
                else if (choice == "5")
                {
                    ShowTable(teacherService, classroomService, studentService);
                }
                else if (choice == "0")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid option.");
                }
            }

            static void ManageStudents(StudentService studentService)
            {
                Console.WriteLine("\n--- Manage Students ---");
                Console.WriteLine("1. Add");
                Console.WriteLine("2. List");
                Console.WriteLine("3. Update");
                Console.WriteLine("4. Delete");
                Console.Write("Choice: ");
                var opt = Console.ReadLine();

                if (opt == "1")
                {
                    Console.Write("Enter name: ");
                    string name = Console.ReadLine() ?? "";
                    Console.Write("Enter Classroom Id: ");
                    int classId = int.Parse(Console.ReadLine() ?? "0");
                    studentService.Add(name, classId);
                }
                else if (opt == "2")
                {
                    foreach (var s in studentService.GetAll())
                        Console.WriteLine($"{s.Id}: {s.Name} (Class {s.ClassroomId})");
                }
                else if (opt == "3")
                {
                    Console.Write("Enter Id: ");
                    int id = int.Parse(Console.ReadLine() ?? "0");
                    Console.Write("New name: ");
                    string name = Console.ReadLine() ?? "";
                    Console.Write("New Classroom Id: ");
                    int classId = int.Parse(Console.ReadLine() ?? "0");
                    studentService.Update(id, name, classId);
                }
                else if (opt == "4")
                {
                    Console.Write("Enter Id: ");
                    int id = int.Parse(Console.ReadLine() ?? "0");
                    studentService.Delete(id);
                }
            }

            static void ManageTeachers(TeacherService teacherService)
            {
                Console.WriteLine("\n--- Manage Teachers ---");
                Console.WriteLine("1. Add");
                Console.WriteLine("2. List");
                Console.WriteLine("3. Update");
                Console.WriteLine("4. Delete");
                Console.Write("Choice: ");
                var opt = Console.ReadLine();

                if (opt == "1")
                {
                    Console.Write("Enter name: ");
                    string name = Console.ReadLine() ?? "";
                    Console.Write("Enter Classroom Id: ");
                    int classId = int.Parse(Console.ReadLine() ?? "0");
                    teacherService.Add(name, classId);
                }
                else if (opt == "2")
                {
                    foreach (var t in teacherService.GetAll())
                        Console.WriteLine($"{t.Id}: {t.Name} (Class {t.ClassroomId})");
                }
                else if (opt == "3")
                {
                    Console.Write("Enter Id: ");
                    int id = int.Parse(Console.ReadLine() ?? "0");
                    Console.Write("New name: ");
                    string name = Console.ReadLine() ?? "";
                    Console.Write("New Classroom Id: ");
                    int classId = int.Parse(Console.ReadLine() ?? "0");
                    teacherService.Update(id, name, classId);
                }
                else if (opt == "4")
                {
                    Console.Write("Enter Id: ");
                    int id = int.Parse(Console.ReadLine() ?? "0");
                    teacherService.Delete(id);
                }
            }

            static void ManageClassrooms(ClassroomService classroomService)
            {
                Console.WriteLine("\n--- Manage Classrooms ---");
                Console.WriteLine("1. Add");
                Console.WriteLine("2. List");
                Console.WriteLine("3. Update");
                Console.WriteLine("4. Delete");
                Console.Write("Choice: ");
                var opt = Console.ReadLine();

                if (opt == "1")
                {
                    Console.Write("Enter name: ");
                    string name = Console.ReadLine() ?? "";
                    classroomService.Add(name);
                }
                else if (opt == "2")
                {
                    foreach (var c in classroomService.GetAll())
                        Console.WriteLine($"{c.Id}: {c.ClassName}");
                }
                else if (opt == "3")
                {
                    Console.Write("Enter Id: ");
                    int id = int.Parse(Console.ReadLine() ?? "0");
                    Console.Write("New name: ");
                    string name = Console.ReadLine() ?? "";
                    classroomService.Update(id, name);
                }
                else if (opt == "4")
                {
                    Console.Write("Enter Id: ");
                    int id = int.Parse(Console.ReadLine() ?? "0");
                    classroomService.Delete(id);
                }
            }

            static void ManageSubjects(SubjectService subjectService)
            {
                Console.WriteLine("\n--- Manage Subjects ---");
                Console.WriteLine("1. Add");
                Console.WriteLine("2. List");
                Console.WriteLine("3. Update");
                Console.WriteLine("4. Delete");
                Console.Write("Choice: ");
                var opt = Console.ReadLine();

                if (opt == "1")
                {
                    Console.Write("Enter name: ");
                    string name = Console.ReadLine() ?? "";
                    Console.Write("Enter Teacher Id: ");
                    int teacherId = int.Parse(Console.ReadLine() ?? "0");
                    subjectService.Add(name, teacherId);
                }
                else if (opt == "2")
                {
                    foreach (var s in subjectService.GetAll())
                        Console.WriteLine($"{s.SubjectId}: {s.SubjectName} (Teacher {s.TeacherId})");
                }
                else if (opt == "3")
                {
                    Console.Write("Enter Id: ");
                    int id = int.Parse(Console.ReadLine() ?? "0");
                    Console.Write("New name: ");
                    string name = Console.ReadLine() ?? "";
                    Console.Write("New Teacher Id: ");
                    int teacherId = int.Parse(Console.ReadLine() ?? "0");
                    subjectService.Update(id, name, teacherId);
                }
                else if (opt == "4")
                {
                    Console.Write("Enter Id: ");
                    int id = int.Parse(Console.ReadLine() ?? "0");
                    subjectService.Delete(id);
                }
            }

            static void ShowTable(TeacherService teacherService, ClassroomService classroomService, StudentService studentService)
            {
                Console.WriteLine("\n--- Teacher - Classroom - Students ---");

                foreach (var teacher in teacherService.GetAll())
                {
                    var classroom = classroomService.GetAll().FirstOrDefault(c => c.Id == teacher.ClassroomId);
                    var students = studentService.GetAll().Where(s => s.ClassroomId == teacher.ClassroomId).ToList();

                    Console.WriteLine($"\nTeacher: {teacher.Name} | Class: {classroom?.ClassName ?? "N/A"}");
                    foreach (var student in students)
                    {
                        Console.WriteLine($"   - {student.Name}");
                    }
                }
            }
        }
    }
}
