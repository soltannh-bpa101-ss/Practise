using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication8.Models
{
    public class Member : BaseEntity
    {
        public string Name { get; set; }
        public string Surname { get; set; }
       
        public int PositionId { get; set; }
        public Position? Position { get; set; }
        public string? ImageUrl { get; set; }
        [NotMapped]
        public IFormFile ImageFile { get; set; }

    }
}
