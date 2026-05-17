namespace pcs_management.Entities;

public class Components
{
    public string Code  { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int ComponentManufacturersId { get; set; }
    public int ComponentTypesId { get; set; }
    
    public ComponentTypes ComponentType { get; set; }
    public ComponentManufacturers  ComponentManufacturer { get; set; }
    public ICollection<PCComponents>  PCComponents { get; set; } = [];
}