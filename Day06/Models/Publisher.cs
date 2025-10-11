using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Day06.Models
{
    [Table("Publishers")]
    public class Publisher
    {
        [Key]
        public int PublisherId { get; set; }

        [StringLength(100)]
        public string? PublisherName { get; set; }

        [StringLength(100)]
        public string? Address { get; set; }

        [StringLength(15)]
        public string? Phone { get; set; }

        public ICollection<Book>? Books { get; set; }
    }
}
