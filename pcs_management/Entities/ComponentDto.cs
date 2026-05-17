namespace pcs_management.Entities;

public class ComponentDto
{
    public string Code  { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    
    public ComponentManufacturerDto Manufacturer { get; set; }
    public ComponentTypeDto Type { get; set; }
}