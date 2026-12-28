using System.ComponentModel.DataAnnotations;

namespace StokEnvanter.Starter.Models;

public sealed class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ürün kodu zorunludur.")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ürün adı zorunludur.")]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }
   

    [Range(0, double.MaxValue, ErrorMessage = "Fiyat negatif olamaz.")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Stok miktarı negatif olamaz.")]
    public int StockQuantity { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Bir kategori seçilmelidir.")]
    public int CategoryId { get; set; }

    public Category? Category { get; set; } 
    public string? ImagePath { get; set; }
}
