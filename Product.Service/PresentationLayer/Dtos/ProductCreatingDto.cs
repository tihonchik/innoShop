namespace PresentationLayer.Dtos;

public class ProductCreatingDto
{
    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    public decimal Price { get; set; }

    public bool Openness { get; set; }

    public DateOnly DateCreated { get; set; } = DateOnly.FromDateTime(DateTime.Now);
}