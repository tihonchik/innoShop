namespace PresentationLayer.Dtos;

public class ProductCreatedDto
{
    public string Id { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    public decimal Price { get; set; }

    public bool Openness { get; set; }

    public DateTime DateCreated { get; set; } = DateTime.Now;

}