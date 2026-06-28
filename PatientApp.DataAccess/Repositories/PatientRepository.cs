using Microsoft.EntityFrameworkCore;
using PatientApp.Core.Entities;
using PatientApp.Core.Interface;
using PatientApp.DataAccess.Context;

namespace PatientApp.DataAccess.Repositories;

public class PatientRepository : IPatientRepository
{
    private readonly PatientDbContext _context;

    public PatientRepository(PatientDbContext context)
    {
        _context = context;
    }

    public async Task AddPatientAsync(Patient patient)
    {
        await _context.Patients.AddAsync(patient);
        await _context.SaveChangesAsync();
    }

    public async Task DeletePatient(Patient patient)
    {
        _context.Patients.Remove(patient);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Patient>> GetAll()
    {
        return await _context.Patients.AsNoTracking().ToListAsync();
    }

    public async Task<Patient> GetByID(int id)
    {
        return await _context.Patients.FindAsync(id);
    }

    public async Task<bool> IsExistTcknAsync(string tckn)
    {
        var isExist = await _context.Patients.AnyAsync(p => p.TCKN == tckn);
        return isExist;
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task UpdatePatient(Patient patient)
    {
        _context.Patients.Update(patient);
        await _context.SaveChangesAsync();
    }
}
