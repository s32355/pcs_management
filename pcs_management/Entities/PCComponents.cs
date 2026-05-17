namespace pcs_management.Entities;

public class PCComponents
{
    public int PCId { get; set; }
    public string ComponentCode { get; set; } = string.Empty;
    public int Amount { get; set; }
    
    public PCs PC { get; set; }
    public Components Component { get; set; }
}