using System.ComponentModel.DataAnnotations;

namespace ProvaPub.Domain.Models
{
    public class BaseEntity
    {
        [Key]
        public int Id { get; set; }
    }
}
