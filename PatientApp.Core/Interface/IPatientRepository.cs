using PatientApp.Core.Entities;

namespace PatientApp.Core.Interface;

public interface IPatientRepository
{
    Task<IEnumerable<Patient>> GetAll();
    Task<Patient> GetByID(int id);
    Task<bool> IsExistTcknAsync(string tckn);
    Task AddPatientAsync(Patient patient);
    Task DeletePatient(Patient patient);
    Task UpdatePatient(Patient patient);
    Task SaveChangesAsync();
}
