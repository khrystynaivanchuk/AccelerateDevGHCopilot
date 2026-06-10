using Library.ApplicationCore;
using Library.ApplicationCore.Entities;

namespace Library.Infrastructure.Data;

public class JsonLoanRepository : ILoanRepository
{
    private readonly JsonData _jsonData;

    public JsonLoanRepository(JsonData jsonData)
    {
        _jsonData = jsonData;
    }

    public async Task<Loan?> GetLoan(int id)
    {
        await _jsonData.EnsureDataLoaded();

        foreach (Loan loan in _jsonData.Loans!)
        {
            if (loan.Id == id)
            {
                Loan populated = _jsonData.GetPopulatedLoan(loan);
                return populated;
            }
        }
        return null;
    }

    public async Task UpdateLoan(Loan loan)
    {
        Loan? existingLoan = null;
        foreach (Loan l in _jsonData.Loans!)
        {
            if (l.Id == loan.Id)
            {
                existingLoan = l;
                break;
            }
        }

        if (existingLoan != null)
        {
            existingLoan.BookItemId = loan.BookItemId;
            existingLoan.PatronId = loan.PatronId;
            existingLoan.LoanDate = loan.LoanDate;
            existingLoan.DueDate = loan.DueDate;
            existingLoan.ReturnDate = loan.ReturnDate;

            await _jsonData.SaveLoans(_jsonData.Loans!);

            await _jsonData.LoadData();
        }
    }

    public async Task<Loan?> GetLoanByBookTitle(string bookTitle)
    {
        await _jsonData.EnsureDataLoaded();

        // Search Books.json for matching title (case-insensitive)
        var matchingBook = _jsonData.Books?.FirstOrDefault(b => 
            b.Title.Equals(bookTitle, StringComparison.OrdinalIgnoreCase));

        if (matchingBook == null)
            return null;

        // Find BookItem with matching BookId
        var bookItem = _jsonData.BookItems?.FirstOrDefault(bi => 
            bi.BookId == matchingBook.Id);

        if (bookItem == null)
            return null;

        // Find loan for this BookItem that hasn't been returned
        var activeLoan = _jsonData.Loans?.FirstOrDefault(l => 
            l.BookItemId == bookItem.Id && l.ReturnDate == null);

        if (activeLoan == null)
            return null; // Book is available

        // Return the active loan so we can display due date
        return _jsonData.GetPopulatedLoan(activeLoan);
    }
}