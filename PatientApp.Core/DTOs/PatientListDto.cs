namespace PatientApp.Core.DTOs;

public class PatientListDto
{
    public int Id { get; set; }
    public string TCKN { get; set; }
    public string FullName { get; set; }
    public string PhoneNumber { get; set; }
    public bool IsActive { get; set; }
}
