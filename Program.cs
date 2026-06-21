
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.OpenApi;
using Scalar.AspNetCore;


var builder = WebApplication.CreateBuilder(args);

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

app.Run();



