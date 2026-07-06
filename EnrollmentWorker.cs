using Microsoft.Extensions.DependencyInjection;

public class EnrollmentWorker
{
    private readonly IServiceScopeFactory _scopeFactory;

    // Now we only accept the Factory - it is a Singleton itself.
    public EnrollmentWorker(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public void ProcessBatch()
    {
        // 1. Creating a temporary scope
        using var scope = _scopeFactory.CreateScope();

        // 2. Getting the Scoped service within the scope
        //var enrollmentService = scope.ServiceProvider.GetRequiredService<IEnrollmentService>();

        // 3. Using the service to perform operations (e.g., fetching all enrollments)
        //var enrollments = enrollmentService.GetAllAsync().Result;

        //When the 'using' block ends, the door closes automatically; the service is immediately cleared from memory!
    }
}