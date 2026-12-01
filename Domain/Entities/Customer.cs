namespace EcommerceApi.Domain.Entities;

public class Customer
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Document { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }

    private Customer() {} // Entity Framework exige Construtor sem parametros

    public static Customer Create(string name, string email, string document)
    {
        return new Customer
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Email = email.Trim().ToLowerInvariant(),
            Document = document.Trim(),
            CreatedAt = DateTime.UtcNow
        };
    }
}