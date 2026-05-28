using HospitalApi.DTOs;

namespace HospitalApi.Services;

public interface IDbService
{
    Task<List<PatientGetDto>> GetPatientsAsync(string? search);
    Task<int> AddBedAssignmentAsync(string pesel, BedAssignmentPostDto dto);
}
