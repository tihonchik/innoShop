namespace Product.Service.PresentationLayer.Dtos;

public class ProductCreatingDto
{
    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    public decimal Price { get; set; }

    public bool Openness { get; set; }

    public DateTime DateCreated { get; set; } = DateTime.Now;
}