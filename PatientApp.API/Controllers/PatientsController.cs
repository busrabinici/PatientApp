using Microsoft.AspNetCore.Mvc;
using PatientApp.Core.DTOs;
using PatientApp.Core.Interface;
using System.Diagnostics;

namespace PatientApp.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PatientsController : ControllerBase
{
    private readonly IPatientService _patientService;

    public PatientsController(IPatientService patientService)
    {
        _patientService = patientService;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var patients = await _patientService.GetAllAsync();
        return Ok(patients);
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var patient = await _patientService.GetByIdAsync(id);
        return Ok(patient);
    }
    [HttpPost]
    public async Task<IActionResult> Add(PatientAddDto patientAddDto)
    {
        var newPatient = await _patientService.AddAsync(patientAddDto);
        return StatusCode(201, newPatient);
    }
    [HttpPut]
    public async Task<IActionResult> Update(PatientUpdateDto patientUpdateDto)
    {
        try
        {
            await _patientService.Update(patientUpdateDto);
            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    [HttpDelete]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _patientService.DeleteAsync(id);
            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
