using SinaHM.ResumeSeedChecks;

if (args.Contains("--unit"))
{
    ResumeSeedUnitChecks.Run();
    return 0;
}

var connection = Environment.GetEnvironmentVariable("SEED_TEST_CONNECTION");
if (string.IsNullOrWhiteSpace(connection))
{
    Console.Error.WriteLine("Set SEED_TEST_CONNECTION to an isolated PostgreSQL server. The checks create and remove databases named sinahm_seed_checks_<random>.");
    return 2;
}

(string Name, Func<TestDatabase, Task> Run)[] scenarios =
[
    ("Creates translated content with real generated IDs", ResumeSeedScenarios.CreatesTranslatedPortfolio),
    ("Preserves edits across repeated startup", ResumeSeedScenarios.PreservesLaterEdits),
    ("Skips an existing partial portfolio", ResumeSeedScenarios.PreservesPartialPortfolio),
    ("Rolls back every row when saving fails", ResumeSeedScenarios.RollsBackOnFailure),
    ("Serializes simultaneous startup attempts", ResumeSeedScenarios.SerializesConcurrentStartups),
];

foreach (var scenario in scenarios)
{
    await using var database = new TestDatabase(connection);
    await database.InitializeAsync();
    await scenario.Run(database);
    Console.WriteLine($"PASS {scenario.Name}");
}
Console.WriteLine($"All {scenarios.Length} PostgreSQL seed checks passed.");
return 0;
