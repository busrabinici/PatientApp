using PatientApp.Core.DTOs;

namespace PatientApp.Core.Interface;

public interface IPatientService
{
    Task<IEnumerable<PatientListDto>> GetAllAsync();
    Task<PatientListDto> GetByIdAsync(int id);
    Task<PatientListDto> AddAsync(PatientAddDto patientAddDto);
    Task Update(PatientUpdateDto patientUpdateDto);
    Task DeleteAsync(int id);
}
