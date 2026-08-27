namespace CodeChallenge.Models
{
    /// <summary>
    /// Stored entity. Input is bound to <see cref="ProductRequest"/> instead, so the
    /// client can never set Id or CreatedDate.
    /// </summary>
    public class Product
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
