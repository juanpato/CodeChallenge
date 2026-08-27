using System.ComponentModel.DataAnnotations;

namespace CodeChallenge.Models
{
    /// <summary>
    /// Payload for POST and PUT. Validation lives here only: with [ApiController] a
    /// violation is rejected with a 400 and problem details before the action runs.
    /// </summary>
    public class ProductRequest
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Range(0.01, 9999.99)]
        public decimal Price { get; set; }
    }
}
