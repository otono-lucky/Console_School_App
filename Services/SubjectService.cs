using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp3.Models;

namespace ConsoleApp3.Services
{
    public class SubjectService
    {
        private readonly List<Subject> _subjects = new();
        private int _idCounter = 1;

        public void Add(string name, int teacherId)
        {
            _subjects.Add(new Subject { SubjectId = _idCounter++, SubjectName = name, TeacherId = teacherId });
        }

        public List<Subject> GetAll() => _subjects;

        public void Update(int id, string newName, int teacherId)
        {
            var subject = _subjects.FirstOrDefault(s => s.SubjectId == id);
            if (subject != null)
            {
                subject.SubjectName = newName;
                subject.TeacherId = teacherId;
            }
        }

        public void Delete(int id) => _subjects.RemoveAll(s => s.SubjectId == id);
    }

}
