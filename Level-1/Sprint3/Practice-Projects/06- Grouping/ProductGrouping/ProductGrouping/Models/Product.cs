namespace ProductGrouping.Models;
  public record Product(
        int Id,
        string Name,
        string Category,
        decimal Price
    );