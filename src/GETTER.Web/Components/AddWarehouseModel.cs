using System.ComponentModel.DataAnnotations;

namespace GETTER.Web.Components;

public sealed class AddWarehouseModel
{
    [Required(ErrorMessage = "Podaj nazwę magazynu.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Nazwa musi mieć od 3 do 50 znaków.")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Podaj symbol magazynu.")]
    [StringLength(10, MinimumLength = 2, ErrorMessage = "Symbol musi mieć od 2 do 10 znaków.")]
    [RegularExpression("^[A-Za-z0-9-]+$", ErrorMessage = "Tylko litery, cyfry i myślnik.")]
    public string Symbol { get; set; } = "";

    [Required]
    public string Type { get; set; } = "Physical";

    public bool IsActive { get; set; } = true;

    [StringLength(200, ErrorMessage = "Adres może mieć najwyżej 200 znaków.")]
    public string? Address { get; set; }

    [StringLength(200, ErrorMessage = "Opis może mieć najwyżej 200 znaków.")]
    public string? Description { get; set; }
}
