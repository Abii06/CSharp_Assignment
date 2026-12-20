
using LearnerProgress.Data;
using LearnerProgress.Repositories.Demonstrations;
using LearnerProgress.Repositories.Implementations;
using LearnerProgress.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using LearnerProgress.AdoNet;
using LearnerProgress.Services.Interfaces;
using LearnerProgress.Services.Implementations;

var configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .Build();

var services = new ServiceCollection();

services.AddDbContext<LearnerDbContext>(options =>
    options.UseLazyLoadingProxies()
    .UseSqlServer(
        configuration.GetConnectionString("DefaultConnection"))
    .LogTo(Console.WriteLine, LogLevel.Information)
    .EnableSensitiveDataLogging());
services.AddScoped<ILearnerRepository, LearnerRepository>();
services.AddScoped<ILearnerService, LearnerService>();
var serviceProvider = services.BuildServiceProvider();

using (var scope = serviceProvider.CreateScope())
{
    var learnerService = scope.ServiceProvider
    .GetRequiredService<ILearnerService>();

    Console.WriteLine("\n===== SERVICE LAYER TEST =====");

    var serviceLearners = learnerService.GetAllLearners();

    foreach (var learner in serviceLearners)
    {
        Console.WriteLine($"{learner.LearnerName} - {learner.Email}");
    }
    var context = scope.ServiceProvider
    .GetRequiredService<LearnerDbContext>();

    var demo = new NPlusOneDemo(context);

    demo.DemonstrateNPlusOne();

    demo.UsingInclude();

    demo.UsingProjection();
    var repository = scope.ServiceProvider
        .GetRequiredService<ILearnerRepository>();

    var learners = repository.GetAllLearners();

    Console.WriteLine("\n===== LEARNERS =====");

    foreach (var learner in learners)
    {
        Console.WriteLine(
            $"{learner.LearnerId} - {learner.LearnerName} - {learner.Email}");
    }
    var adoRepository = new LearnerAdoNetRepository(
    configuration.GetConnectionString("DefaultConnection")!);

    var stopwatch = new Stopwatch();

    // EF Core
    stopwatch.Start();

    var efReports = demo.GetEnrollmentReportUsingEFCore();

    stopwatch.Stop();
    long efTime = stopwatch.ElapsedMilliseconds;

    // ADO.NET
    stopwatch.Restart();

    var adoReports = adoRepository.GetEnrollmentReport();

    stopwatch.Stop();
    long adoTime = stopwatch.ElapsedMilliseconds;

    Console.WriteLine("\n===== EF CORE REPORT =====");

    foreach (var report in efReports)
    {
        Console.WriteLine(
            $"{report.LearnerId} - {report.LearnerName} - {report.EnrollmentCount}");
    }

    Console.WriteLine("\n===== ADO.NET REPORT =====");

    foreach (var report in adoReports)
    {
        Console.WriteLine(
            $"{report.LearnerId} - {report.LearnerName} - {report.EnrollmentCount}");
    }

    Console.WriteLine("\n===== PERFORMANCE COMPARISON =====");
    Console.WriteLine($"EF Core: {efTime} ms");
    Console.WriteLine($"ADO.NET: {adoTime} ms");
}
Console.WriteLine("Learner Progress application started.");
