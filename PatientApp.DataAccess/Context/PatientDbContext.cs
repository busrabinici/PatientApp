using Microsoft.EntityFrameworkCore;
using PatientApp.Core.Entities;

namespace PatientApp.DataAccess.Context;

public class PatientDbContext : DbContext
{
    public PatientDbContext(DbContextOptions<PatientDbContext> options) : base(options)
    {
    }
    public DbSet<Patient> Patients { get; set; }

}
