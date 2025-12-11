using System.ComponentModel.DataAnnotations;

namespace EcoTrade.Core.Entities
{
    public class Review : BaseEntity
    {
        [Required]
        public int Rating { get; set; } 

        [Required]
        public string Comment { get; set; }        
        public Guid ProductId { get; set; }
        public Product Product { get; set; }

       
        public Guid? UserId { get; set; }
        public User? User { get; set; }
    }
}