namespace onthi3.Models
{
    public class StudentService
    {
        private readonly List<Student> _students = new List<Student>
        {
            new Student { Id = 1, Name = "John Doe", Age = 20, Lop = "A1", Email = "abc@gmail.com", Phone = "12154545", Ngaysinh = new DateTime(2003, 1, 1) },
                new Student { Id = 2, Name = "Jane Smith", Age = 21, Lop = "A2", Email = "abc@gmail.com", Phone = "336644", Ngaysinh = new DateTime(2002, 2, 2) },
                new Student { Id = 3, Name = "Alice Johnson", Age = 22, Lop = "A3", Email = "abc@gmail.com", Phone = "155557", Ngaysinh = new DateTime(2001, 3, 3) },
        };
        public List<Student> GetAllStudents()
        {
            return _students;
        }
        public void add(Student student)
        {
            student.Id = _students.Any() ? _students.Max(x => x.Id) + 1 : 1;
            _students.Add(student);
        }
        public Student? getStudentById(int id)
        {
            return _students.FirstOrDefault(x => x.Id == id);
        }
        public void delete(int id)
        {
            var item=getStudentById(id);
            if (item != null)
            {
                _students.Remove(item);
            }
        }
        public void update(Student student)
        {
            var item = getStudentById(student.Id);
            if (item != null)
            {
                item.Name = student.Name;
                item.Age = student.Age;
                item.Lop = student.Lop;
                item.Email = student.Email;
                item.Phone = student.Phone;
                item.Ngaysinh = student.Ngaysinh;
            }
        }
    }
}
