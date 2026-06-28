namespace PatientApp.Core.DTOs;

public class PatientAddDto
{
    public string TCKN { get; set; }
    public string FullName { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
}
