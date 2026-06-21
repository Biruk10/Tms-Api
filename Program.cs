
using Microsoft.AspNetCore.Authentication;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services
.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = "TrainingScheme";
    options.DefaultChallengeScheme = "TrainingScheme";
})
.AddScheme<AuthenticationSchemeOptions, TrainingAuthHandler>("TrainingScheme", null);

builder.Services.AddAuthorization();

// Add services to the container.
builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();
builder.Services.AddSingleton<EnrollmentWorker>();

// የCaptive Dependency መመርመሪያ ማሽን (ከ builder.Build በፊት መሆን አለበት)
builder.Host.UseDefaultServiceProvider(options =>
{
    options.ValidateScopes = true;     
    options.ValidateOnBuild = true;    
});

//payment options 
builder.Services.AddOptions<PaymentOptions>()
    .BindConfiguration("Payments")       // ከ appsettings.json "Payments" ሴክሽን ጋር ያገናኛል
    .ValidateDataAnnotations()           // ከላዩ ላይ የጻፍናቸውን [Required] እና [Range] ህጎች ይፈትሻል
    .ValidateOnStart();                  // ⚠️ አፑ ገና ሲነሳ መጀመሪያ ይህንን ህግ መርምር ይለዋል


var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseMiddleware<RequestLoggingMiddleware>();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();



app.MapGet("/api/assessments/results", () => Results.Ok(new
{
    courseCode = "CS-101",
    studentId = "S-001",
    letterGrade = "A"
})).RequireAuthorization();
//app.MapControllers();

// 1. New student enrollment (POST)
app.MapPost("/api/enrollments", async (EnrollmentRequest request, IEnrollmentService enrollmentService) =>
{
    var record = await enrollmentService.EnrollAsync(request.StudentId, request.CourseCode);
    
    // የ 201 Created ምላሽ ከነ አዲሱ መለያ አድራሻ (Location Header) ጋር ይመልሳል
    return Results.Created($"/api/enrollments/{record.Id}", record);
}).RequireAuthorization();

//2. Get enrollment by ID (GET)
app.MapGet("/api/enrollments", async (IEnrollmentService enrollmentService) =>
{
    var enrollments = await enrollmentService.GetAllAsync();
    return Results.Ok(enrollments);
}).RequireAuthorization();

//3. Delete enrollment by ID (DELETE)
app.MapDelete("/api/enrollments/{id}", async (string id, IEnrollmentService enrollmentService) =>
{
    var deleted = await enrollmentService.DeleteAsync(id);
    
    // ከተሰረዘ 204 NoContent፣ ካልተገኘ ደግሞ 404 NotFound ይመልሳል
    return deleted 
        ? Results.NoContent() 
        : Results.NotFound(new { message = $"Enrollment {id} not found" });
}).RequireAuthorization();

app.Run();
//4.Data Transfer Object (DTO) for enrollment request
public record EnrollmentRequest(string StudentId, string CourseCode);


