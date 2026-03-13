using Library.Infrastructure.Data;
using Microsoft.Extensions.Configuration;

namespace Library.UnitTests.Infrastructure.Data;

public sealed class JsonDataFixture : IAsyncLifetime
{
    public string TempDirectory { get; private set; } = string.Empty;
    public JsonData JsonData { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        string solutionRoot = FindSolutionRoot();
        string sourceJsonDirectory = Path.Combine(solutionRoot, "src", "Library.Console", "Json");

        TempDirectory = Path.Combine(Path.GetTempPath(), "LibraryInfraTests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(TempDirectory);

        CopySeedJson(sourceJsonDirectory, TempDirectory, "Authors.json");
        CopySeedJson(sourceJsonDirectory, TempDirectory, "Books.json");
        CopySeedJson(sourceJsonDirectory, TempDirectory, "BookItems.json");
        CopySeedJson(sourceJsonDirectory, TempDirectory, "Patrons.json");
        CopySeedJson(sourceJsonDirectory, TempDirectory, "Loans.json");

        var settings = new Dictionary<string, string?>
        {
            ["JsonPaths:Authors"] = Path.Combine(TempDirectory, "Authors.json"),
            ["JsonPaths:Books"] = Path.Combine(TempDirectory, "Books.json"),
            ["JsonPaths:BookItems"] = Path.Combine(TempDirectory, "BookItems.json"),
            ["JsonPaths:Patrons"] = Path.Combine(TempDirectory, "Patrons.json"),
            ["JsonPaths:Loans"] = Path.Combine(TempDirectory, "Loans.json")
        };

        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(settings)
            .Build();

        JsonData = new JsonData(configuration);
        await JsonData.LoadData();
    }

    public Task DisposeAsync()
    {
        if (!string.IsNullOrWhiteSpace(TempDirectory) && Directory.Exists(TempDirectory))
        {
            Directory.Delete(TempDirectory, recursive: true);
        }

        return Task.CompletedTask;
    }

    private static void CopySeedJson(string sourceDirectory, string destinationDirectory, string fileName)
    {
        string sourceFile = Path.Combine(sourceDirectory, fileName);
        string destinationFile = Path.Combine(destinationDirectory, fileName);
        File.Copy(sourceFile, destinationFile, overwrite: true);
    }

    private static string FindSolutionRoot()
    {
        DirectoryInfo? current = new DirectoryInfo(AppContext.BaseDirectory);

        while (current is not null)
        {
            string solutionPath = Path.Combine(current.FullName, "AccelerateDevGHCopilot.sln");
            if (File.Exists(solutionPath))
            {
                return current.FullName;
            }

            current = current.Parent;
        }

        throw new DirectoryNotFoundException("Could not locate the solution root for test JSON seed data.");
    }
}
