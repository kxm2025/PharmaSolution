using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class MedicinesController : ControllerBase
{
    private readonly IMedicineService _medicineService;

    public MedicinesController(IMedicineService medicineService)
    {
        _medicineService = medicineService;
    }

    [HttpGet("GetMedicines")]
    public IActionResult Get()
    {
        var medicines = _medicineService.GetAllMedicines();
        return Ok(medicines);
    }

    [HttpPost("AddMedicines")]
    public IActionResult AddMedicines([FromBody] List<Medicine> medicines)
    {
        if (medicines == null || medicines.Count == 0)
        {
            return BadRequest("No medicines provided.");
        }

        _medicineService.AddMedicines(medicines);
        return Ok(medicines);
    }
}
