using System.ComponentModel.DataAnnotations;

public class Product
{
    [Required]
    public string Name { get; set; }

    [Range(1, 10000)]
    public decimal Price { get; set; }
}
