using Microsoft.AspNetCore.Mvc;

namespace TmsApi.Controllers;

[ApiController]
[Route("api/enrollments")]
public class EnrollmentsController : ControllerBase
{
    private readonly IEnrollmentService _enrollmentService;

    // በሴሽኑ ህግ መሰረት ሰርቪሱን በኮንስትራክተር በኩል እንቀበላለን
    public EnrollmentsController(IEnrollmentService enrollmentService)
    {
        _enrollmentService = enrollmentService;
    }

    // 1. GET /api/enrollments - ሁሉንም ሪከርዶች ማውጣት
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var enrollments = await _enrollmentService.GetAllAsync();
        return Ok(enrollments);
    }

    // 2. GET /api/enrollments/{id} - አንድ ሪከርድ ብቻ በ ID መፈለግ
    [HttpGet("{id}", Name = "GetById")]
    public async Task<IActionResult> GetById(string id)
    {
        var record = await _enrollmentService.GetByIdAsync(id);
        return record is not null ? Ok(record) : NotFound();
    }

    // 3. POST /api/enrollments - አዲስ ተማሪ መመዝገብ (201 Created)
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateEnrollmentRequest request)
    {
        var record = await _enrollmentService.EnrollAsync(request.StudentId, request.CourseCode);
        
        // ይህ መስመር 201 ስታተስ እና የ Location Headerን በ REST ህግ መሰረት ያዋቅራል
        return CreatedAtAction(nameof(GetById), new { id = record.Id }, record);
    }

    // 4. DELETE /api/enrollments/{id} - ምዝገባን መሰረዝ (204 No Content)
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var deleted = await _enrollmentService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}

// ለ POST ጥያቄ የሚሆን የመረጃ ፎርም (DTO)
public record CreateEnrollmentRequest(string StudentId, string CourseCode);