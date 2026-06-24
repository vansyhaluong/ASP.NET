using System.ComponentModel.DataAnnotations;

namespace onthi1.Models
{
    public class Product
    {
        public int Id { get; set; }
        [Required(ErrorMessage ="Name không được để trống!")]
        [StringLength(100, MinimumLength = 3,ErrorMessage ="Vui lòng nhập đúng thông tin!")]
        [RegularExpression(@".*\S.*",ErrorMessage ="Tên không chỉ được chứa khoảng trắng")]
        public string? Name { get; set; }
        [Required(ErrorMessage ="Giá không được để trống")]
        [Range(1,int.MaxValue,ErrorMessage ="Giá phải lớn hơn 0")]
        public int Price { get; set; }
        
        
    }
}
