using System.ComponentModel.DataAnnotations;
using System;
public class Product
{
    public int Id { get; set; }
    [Required]
    public required string Name { get; set; }
    [Range(0, double.MaxValue, ErrorMessage = "Price must be a non-negative value.")]
    public decimal Price { get; set; }
}