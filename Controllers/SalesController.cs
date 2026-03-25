using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class SalesController : ControllerBase
{
    private readonly ISaleRecordService _saleService;

    public SalesController(ISaleRecordService saleService)
    {
        _saleService = saleService;
    }

    [HttpGet("GetAllSales")]
    public IActionResult Get() => Ok(_saleService.GetAllSales());

    [HttpPost("AddSales")]
    public IActionResult AddSales([FromBody] List<SaleRecord> saleRecords)
    {
        if (saleRecords == null || saleRecords.Count == 0)
            return BadRequest("No sales provided.");

        _saleService.AddSales(saleRecords);
        return Ok(saleRecords);
    }
}
