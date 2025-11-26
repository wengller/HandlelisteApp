namespace HandlelisteApp.Models;

// Alışveriş listesindeki bir ürünü temsil eden sınıf
public class ShoppingItem
{
    // Her ürün için benzersiz Id
    public Guid Id { get; set; } = Guid.NewGuid();

    // Ürün adı (zorunlu)
    public string Name { get; set; } = string.Empty;

    // Miktar (varsayılan 1)
    public int Quantity { get; set; } = 1;

    // Kategori (Frukt & Grønt, Meieri, Kjøtt, Bakervarer, Annet)
    public string Category { get; set; } = "Annet";

    // Tahmini fiyat (zorunlu değil)
    public decimal? EstimatedPrice { get; set; }

    // Ürün satın alındı mı?
    public bool IsPurchased { get; set; } = false;
}
