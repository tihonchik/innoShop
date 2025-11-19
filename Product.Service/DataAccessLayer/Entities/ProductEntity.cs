namespace Product.Service.DataAccessLayer.Entities;

public class ProductEntity
{
    public string Id { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    public decimal Price { get; set; }

    public bool Openness { get; set; }

    public string UserId { get; set; } = null!;

    public DateTime DateCreated { get; set; } = DateTime.Now;
}