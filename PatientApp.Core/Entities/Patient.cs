namespace PatientApp.Core.Entities;

public class Patient : BaseEntity
{
    public string TCKN { get; set; }
    public string FullName { get; set; }
    public string PhoneNumber { get; set; }
}
