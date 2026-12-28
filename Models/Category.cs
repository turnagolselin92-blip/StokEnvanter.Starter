using System.ComponentModel.DataAnnotations;

namespace StokEnvanter.Starter.Models;

public sealed class Category
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Kategori adı zorunludur.")]
    public string Name { get; set; } = string.Empty;

    public ICollection<Product> Products { get; set; } = new List<Product>();
}
