using System.ComponentModel.DataAnnotations;

namespace CodeChallenge.Models
{
    public class Product
    {
        public int Id { get; set; }
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        public string Description { get; set; }
        [Required]
        [Range(0, 9999.99)]
        public decimal Price { get; set; }

        public DateTime CreatedDate { get; set; }

        public Product(int id , string name, string description, decimal price)
        {
            Id = id;
            Name = name;
            Description = description;
            if (price > 0)
            {
                Price = price;
            }
            CreatedDate = DateTime.Now;
        }
    }
}
