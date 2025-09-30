using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp3.Models;

namespace ConsoleApp3.Services
{
    public class TeacherService
    {
        private readonly List<Teacher> _teachers = new();
        private int _idCounter = 1;

        public void Add(string name, int classroomId)
        {
            _teachers.Add(new Teacher { Id = _idCounter++, Name = name, ClassroomId = classroomId });
        }

        public List<Teacher> GetAll() => _teachers;

        public void Update(int id, string newName, int classroomId)
        {
            var teacher = _teachers.FirstOrDefault(t => t.Id == id);
            if (teacher != null)
            {
                teacher.Name = newName;
                teacher.ClassroomId = classroomId;
            }
        }

        public void Delete(int id) => _teachers.RemoveAll(t => t.Id == id);
    }

}
