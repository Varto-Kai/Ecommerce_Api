namespace EcommerceApi.Domain.Entities;

using EcommerceApi.Domain.Common;

public class Product
{
    public Guid Id { get; private set;}
    public string Sku { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public int StockQuantity { get; private set; }
    public bool IsActive { get; private set; }

    private Product() { }

    public static Product Create(string sku, string name, decimal price, int stockQuantity)
    {
        return new Product
        {
            Id = Guid.NewGuid(),
            Sku = sku.ToUpperInvariant(),
            Name = name,
            Price = price,
            StockQuantity = stockQuantity,
            IsActive = true
        };
    }

    public Result DebitStock(int quantity)
    {
        if (quantity <= 0)
        {
            return Result.Failure(new Error("Product.InvalidQuantity", "A quantidade requisitada deve ser maior que zero"));
        }

        if (StockQuantity < quantity)
        {
            return Result.Failure(new Error("Product.InsufficientStock", $"Estoque Insuficiente para o Produto '{Name}'."));
        }

        StockQuantity -= quantity;
        return Result.Success();
    }
}