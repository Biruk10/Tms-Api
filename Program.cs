

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using TmsApi.Data;
using TmsApi.Entities;



var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<TmsDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("TmsDatabase"))
    .LogTo(Console.WriteLine, LogLevel.Information)
    .EnableSensitiveDataLogging());

builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
    {
        if (context.Exception != null)
        {
            context.ProblemDetails.Detail = context.Exception.Message;
        }
    };
});// problem Details middleware for better error responses


builder.Services.AddControllers();
builder.Services.AddOpenApi();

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
builder.Services.AddSingleton<IEnrollmentService, EnrollmentService>();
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

app.Environment.EnvironmentName = "Development";

// if(!app.Environment.IsDevelopment())
// {
//     app.UseExceptionHandler();
// }

app.UseDeveloperExceptionPage();

app.UseExceptionHandler();
app.UseStatusCodePages(); // empty 404 errors changes to JSON

// Configure the HTTP request pipeline.
app.UseMiddleware<RequestLoggingMiddleware>();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapGet("/api/assessments/results", () => Results.Ok(new
{
    courseCode = "CS-101",
    studentId = "S-001",
    letterGrade = "A"
})).RequireAuthorization();

app.MapGet("/api/error", () =>
{
    throw new Exception("Simulated database failure for ProblemDetails testing");
});

app.MapControllers();

// 📌 [የሙከራ ዳታ ማዘጋጃ ክፍል] - ከ app.Run(); በፊት በትክክል እዚህ ቦታ ላይ አስቀምጠው
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<TmsDbContext>();
    
    // የቆዩ ማይግሬሽኖች ካሉ በራስ-ሰር ይጭናል
    context.Database.Migrate(); 

    // ዳታቤዙ ባዶ መሆኑን ካረጋገጠ በኋላ የሙከራ መረጃዎችን ይሞላል
    if (!context.Students.Any())
    {
        var students = new List<Student>
        {
            new() { RegistrationNumber = "TMS-2026-0001", Name = "Alice Smith", GPA = 3.8m, IsActive = true },
            new() { RegistrationNumber = "TMS-2026-0002", Name = "Bob Jones", GPA = 2.9m, IsActive = true },
            new() { RegistrationNumber = "TMS-2026-0003", Name = "Charlie Brown", GPA = 3.4m, IsActive = false },
            new() { RegistrationNumber = "TMS-2026-0004", Name = "Diana Prince", GPA = 3.9m, IsActive = true },
            new() { RegistrationNumber = "TMS-2026-0005", Name = "Evan Wright", GPA = 2.5m, IsActive = true }
        };
        context.Students.AddRange(students);

        var courses = new List<Course>
        {
            new() { Code = "CS-101", Title = "Introduction to Computer Science", Capacity = 30 },
            new() { Code = "CS-201", Title = "Data Structures and Algorithms", Capacity = 25 },
            new() { Code = "MAT-101", Title = "Calculus I", Capacity = 40 }
        };
        context.Courses.AddRange(courses);
        context.SaveChanges();

        var enrollments = new List<Enrollment>
        {
            new() { StudentId = students[0].Id, CourseId = courses[0].Id, Grade = 4.0m },
            new() { StudentId = students[0].Id, CourseId = courses[1].Id, Grade = 3.6m },
            new() { StudentId = students[1].Id, CourseId = courses[0].Id, Grade = 2.8m },
            new() { StudentId = students[3].Id, CourseId = courses[1].Id, Grade = 3.9m }
        };
        context.Enrollments.AddRange(enrollments);
        context.SaveChanges();
    }
}


app.Run();



