using Library.ApplicationCore.Entities;
using Library.Infrastructure.Data;
using System.Text.Json;

namespace Library.UnitTests.Infrastructure.Data;

public class JsonLoanRepositoryTests : IClassFixture<JsonDataFixture>
{
    private readonly JsonDataFixture _fixture;
    private readonly JsonLoanRepository _repository;

    public JsonLoanRepositoryTests(JsonDataFixture fixture)
    {
        _fixture = fixture;
        _repository = new JsonLoanRepository(_fixture.JsonData);
    }

    [Fact(DisplayName = "JsonLoanRepository.GetLoan: Returns populated loan when the loan exists")]
    public async Task GetLoan_ReturnsPopulatedLoan_WhenLoanExists()
    {
        Loan? loan = await _repository.GetLoan(1);

        Assert.NotNull(loan);
        Assert.Equal(1, loan.Id);
        Assert.NotNull(loan.BookItem);
        Assert.NotNull(loan.BookItem!.Book);
        Assert.NotNull(loan.Patron);
        Assert.Equal(22, loan.PatronId);
    }

    [Fact(DisplayName = "JsonLoanRepository.GetLoan: Returns null when loan does not exist")]
    public async Task GetLoan_ReturnsNull_WhenLoanDoesNotExist()
    {
        Loan? loan = await _repository.GetLoan(-999);

        Assert.Null(loan);
    }

    [Fact(DisplayName = "JsonLoanRepository.UpdateLoan: Persists changed due date and return date")]
    public async Task UpdateLoan_PersistsLoanChanges()
    {
        Loan? loan = await _repository.GetLoan(1);
        Assert.NotNull(loan);

        DateTime updatedDueDate = loan.DueDate.AddDays(3);
        DateTime updatedReturnDate = new DateTime(2030, 1, 2, 3, 4, 5, DateTimeKind.Unspecified);

        loan.DueDate = updatedDueDate;
        loan.ReturnDate = updatedReturnDate;

        await _repository.UpdateLoan(loan);

        Loan? reloadedLoan = await _repository.GetLoan(1);

        Assert.NotNull(reloadedLoan);
        Assert.Equal(updatedDueDate, reloadedLoan.DueDate);
        Assert.Equal(updatedReturnDate, reloadedLoan.ReturnDate);

        string loansFilePath = Path.Combine(_fixture.TempDirectory, "Loans.json");
        await using FileStream stream = File.OpenRead(loansFilePath);
        List<Loan>? persistedLoans = await JsonSerializer.DeserializeAsync<List<Loan>>(stream);

        Assert.NotNull(persistedLoans);
        Loan? persistedLoan = persistedLoans!.FirstOrDefault(l => l.Id == 1);
        Assert.NotNull(persistedLoan);
        Assert.Equal(updatedDueDate, persistedLoan.DueDate);
        Assert.Equal(updatedReturnDate, persistedLoan.ReturnDate);
    }
}
