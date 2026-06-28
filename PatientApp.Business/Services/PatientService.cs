using PatientApp.Core.DTOs;
using PatientApp.Core.Entities;
using PatientApp.Core.Interface;

namespace PatientApp.Business.Services;

public class PatientService : IPatientService
{
    private readonly IPatientRepository _repository;

    public PatientService(IPatientRepository repository)
    {
        _repository = repository;
    }

    public async Task<PatientListDto> AddAsync(PatientAddDto patientAddDto)
    {
        var newPatient = new Patient
        {
            TCKN = patientAddDto.TCKN,
            FullName = patientAddDto.FullName,
            PhoneNumber = patientAddDto.PhoneNumber
        };
        await _repository.AddPatientAsync(newPatient);
        await _repository.SaveChangesAsync();
        return new PatientListDto
        {
            Id = newPatient.Id,
            TCKN = newPatient.TCKN,
            FullName = newPatient.FullName,
            PhoneNumber = newPatient.PhoneNumber,
            IsActive = newPatient.IsActive
        };
    }

    public async Task DeleteAsync(int id)
    {
        var delPAtient = await _repository.GetByID(id);
        if (delPAtient == null) throw new Exception("böyle bir hasta bulunamadı.");
        await _repository.DeletePatient(delPAtient);

    }

    public async Task<IEnumerable<PatientListDto>> GetAllAsync()
    {
        var patients = await _repository.GetAll();
        return patients.Select(p => new PatientListDto
        {
            Id = p.Id,
            TCKN = p.TCKN,
            FullName = p.FullName,
            PhoneNumber = p.PhoneNumber,
            IsActive = p.IsActive
        }).ToList();
    }

    public async Task<PatientListDto> GetByIdAsync(int id)
    {
        var patient = await _repository.GetByID(id);
        if (patient == null) throw new Exception("hasta bulunamadı");
        return new PatientListDto
        {
            Id = patient.Id,
            TCKN = patient.TCKN,
            FullName = patient.FullName,
            PhoneNumber = patient.PhoneNumber,
            IsActive = patient.IsActive
        };
    }

    public async Task Update(PatientUpdateDto patientUpdateDto)
    {
        var updatePatient = await _repository.GetByID(patientUpdateDto.Id);
        if (updatePatient == null) throw new Exception("hasta sistemde kayıtlı değil");
        updatePatient.Id = patientUpdateDto.Id;
        updatePatient.TCKN = patientUpdateDto.TCKN;
        updatePatient.PhoneNumber = patientUpdateDto.PhoneNumber;
        updatePatient.FullName = patientUpdateDto.FullName;
        await _repository.UpdatePatient(updatePatient);

    }
}
