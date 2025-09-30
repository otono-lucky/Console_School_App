using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp3.Models;

namespace ConsoleApp3.Services
{
    public class StudentService
    {
        private readonly List<Student> _students = new ();
        private int _idCounter = 1;

        public void Add(string name, int classroomId)
        {
            _students.Add(new Student { Id = _idCounter++, Name = name, ClassroomId = classroomId });
        }

        public List<Student> GetAll() => _students;

        public void Update(int id, string newName, int classroomId)
        {
            var student = _students.FirstOrDefault(s => s.Id == id);
            if (student != null)
            {
                student.Name = newName;
                student.ClassroomId = classroomId;
            }
        }

        public void Delete(int id) => _students.RemoveAll(s => s.Id == id);
    }

}
