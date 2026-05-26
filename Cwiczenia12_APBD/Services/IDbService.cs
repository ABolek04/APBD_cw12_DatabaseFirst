using Cwiczenia12_APBD.DTOs;

namespace Cwiczenia12_APBD.Services;

public interface IDbService
{
    Task<IEnumerable<GetPatientsDTO>> GetPatients(string? search);
}