using Microsoft.Extensions.DependencyInjection;

public class EnrollmentWorker
{
    private readonly IServiceScopeFactory _scopeFactory;

    // አሁን የምንቀበለው ፋብሪካውን (Factory) ብቻ ነው - እሱ ራሱ Singleton ነው
    public EnrollmentWorker(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public void ProcessBatch()
    {
        // 1. ለአፍታ የሚቆይ ጊዜያዊ በር (Scope) መፍጠር
        using var scope = _scopeFactory.CreateScope();

        // 2. በዚያ በር በኩል የ Scoped ሰርቪሱን ጠይቆ ማውጣት
        var enrollmentService = scope.ServiceProvider.GetRequiredService<IEnrollmentService>();

        // 3. ሰርቪሱን ተጠቅሞ ስራ መስራት (ለምሳሌ ሁሉንም ማውጣት)
        var enrollments = enrollmentService.GetAllAsync().Result;

        // የ 'using' ብሎክ ሲያልቅ በሩ በራሱ ይዘጋል፤ ሰርቪሱም ከሜሞሪ ወዲያውኑ ይጸዳል!
    }
}