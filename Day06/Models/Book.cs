using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Day06.Models
{
    [Table("Books")]
    public class Book
    {
        [Key]
        public int BookId { get; set; }

        [Display(Name = "Tên sách")]
        [StringLength(200)]
        public string? Title { get; set; }

        [Display(Name = "Tác giả")]
        [StringLength(100)]
        public string? Author { get; set; }

        [Display(Name = "Năm xuất bản")]
        public int ReleaseYear { get; set; }

        [Display(Name = "Giá")]
        public double Price { get; set; }

        [Display(Name = "Mô tả")]
        public string? Description { get; set; }

        // Khóa ngoại
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public int PublisherId { get; set; }
        public Publisher? Publisher { get; set; }
    }
}
