using pcs_management.Entities;

namespace pcs_management.Services;

public interface IPCsService
{
    Task<IEnumerable<PCDto>> GetPCs();
    Task<PCWithComponentsDto> GetComponentsByPcId(int pcId);
    Task<PCDto> CreatePc(PayloadPc payloadPc);
    Task<PCDto> UpdatePc(int id, PayloadPc payloadPc);
    Task DeletePc(int id);
}