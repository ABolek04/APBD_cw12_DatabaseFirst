using System.Collections.Generic;
using System.Threading.Tasks;
using Cwiczenia12_APBD.DTOs;

namespace Cwiczenia12_APBD.Services;

public interface IDbService
{
    Task<IEnumerable<GetPatientsDTO>> GetPatients(string? search);
    Task AssignBeds(string pesel, AssignBedDTO assignBedDto);
}