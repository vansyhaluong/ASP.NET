using System.ComponentModel.DataAnnotations;

namespace onthi3.Models
{
    public class Student
    {
        public int Id { get; set; }
        [Required(ErrorMessage ="Tên không được để trống")]
        [StringLength(50,MinimumLength =3,ErrorMessage = "Tên phải từ 3 đến 50 ký tự")]
        public string? Name { get; set; }
        [Required(ErrorMessage = "Tuổi không được để trống")]
        [Range(18,60,ErrorMessage = "Tuổi phải từ 18 đến 60")]
        public int Age { get; set; }
        public string? Lop { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public DateTime Ngaysinh { get; set; }
    }
}
