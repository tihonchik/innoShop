using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccessLayer.Entities;

[Table("AspNetProducts")]
public class ProductEntity
{
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    public bool Openness { get; set; }

    public string UserId { get; set; } = null!;

    public DateOnly DateCreated { get; set; } = DateOnly.FromDateTime(DateTime.Now);

    public bool SoftDelete { get; set; }

    public ProductEntity Clone()
    {
        return new ProductEntity
        {
            Id = this.Id,
            Name = this.Name,
            Description = this.Description,
            Price = this.Price,
            Openness = this.Openness,
            UserId = this.UserId,
            DateCreated = this.DateCreated,
            SoftDelete = this.SoftDelete
        };
    }
}