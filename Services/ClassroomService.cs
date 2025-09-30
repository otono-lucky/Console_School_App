using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp3.Models;

namespace ConsoleApp3.Services
{
    public class ClassroomService
    {
        private readonly List<Classroom> _classrooms = new();
        private int _idCounter = 1;

        public void Add(string name)
        {
            _classrooms.Add(new Classroom { Id = _idCounter++, ClassName = name });
        }

        public List<Classroom> GetAll() => _classrooms;

        public void Update(int id, string newName)
        {
            var classroom = _classrooms.FirstOrDefault(c => c.Id == id);
            if (classroom != null)
            {
                classroom.ClassName = newName;
            }
        }

        public void Delete(int id) => _classrooms.RemoveAll(c => c.Id == id);
    }

}
