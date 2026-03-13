using Library.ApplicationCore;
using Library.ApplicationCore.Entities;
using Library.Infrastructure.Data;
using Microsoft.Extensions.Configuration;
using NSubstitute;

namespace Library.UnitTests.Infrastructure.JsonLoanRepositoryTests;

public class GetLoanTest
{
    private readonly ILoanRepository _mockLoanRepository;
    private readonly JsonLoanRepository _jsonLoanRepository;
    private readonly IConfiguration _configuration;
    private readonly JsonData _jsonData;

    public GetLoanTest()
    {
        _mockLoanRepository = Substitute.For<ILoanRepository>();

        string solutionRoot = FindSolutionRoot();
        Dictionary<string, string?> settings = new()
        {
            ["JsonPaths:Authors"] = Path.Combine(solutionRoot, "src", "Library.Console", "Json", "Authors.json"),
            ["JsonPaths:Books"] = Path.Combine(solutionRoot, "src", "Library.Console", "Json", "Books.json"),
            ["JsonPaths:BookItems"] = Path.Combine(solutionRoot, "src", "Library.Console", "Json", "BookItems.json"),
            ["JsonPaths:Patrons"] = Path.Combine(solutionRoot, "src", "Library.Console", "Json", "Patrons.json"),
            ["JsonPaths:Loans"] = Path.Combine(solutionRoot, "src", "Library.Console", "Json", "Loans.json")
        };

        _configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(settings)
            .Build();

        _jsonData = new JsonData(_configuration);
        _jsonLoanRepository = new JsonLoanRepository(_jsonData);
    }

    [Fact(DisplayName = "JsonLoanRepository.GetLoan: Returns loan when loan ID is found")]
    public async Task GetLoan_ReturnsLoan_WhenLoanIdIsFound()
    {
        int loanId = 1;
        _mockLoanRepository.GetLoan(loanId).Returns(new Loan { Id = loanId });

        Loan? expectedLoan = await _mockLoanRepository.GetLoan(loanId);
        Loan? actualLoan = await _jsonLoanRepository.GetLoan(loanId);

        Assert.NotNull(expectedLoan);
        Assert.NotNull(actualLoan);
        Assert.Equal(expectedLoan!.Id, actualLoan!.Id);
    }

    private static string FindSolutionRoot()
    {
        DirectoryInfo? current = new DirectoryInfo(AppContext.BaseDirectory);

        while (current is not null)
        {
            if (File.Exists(Path.Combine(current.FullName, "AccelerateDevGHCopilot.sln")))
            {
                return current.FullName;
            }

            current = current.Parent;
        }

        throw new DirectoryNotFoundException("Could not locate the solution root.");
    }
}
