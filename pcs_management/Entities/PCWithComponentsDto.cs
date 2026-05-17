namespace pcs_management.Entities;

public class PCWithComponentsDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public double Weight { get; set; }
    public int Warranty { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Stock { get; set; }

    public IEnumerable<PCComponentDto> Components { get; set; } = [];
}