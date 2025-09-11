# Adding and Modifying Data

All employment data is currently hardcoded in the `Program.cs` file of the `EmploymentHistory.ConsoleApp` project.

## How to Add a New Job

To add a new job, simply add a new `JobEmployment` record to the `history` object in `Program.cs`.

```csharp
history.AddJob(new JobEmployment(
    startDate: new DateTime(2025, 9, 1),
    endDate: new DateTime(2028, 9, 1),
    employer: "New Employer",
    job: "New Role",
    location: "Your City",
    type: JobType.DirectHire,
    apps: [] // Optional list of apps/projects
));
