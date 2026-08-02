using Ynab.Api.Client.Enums;
using Ynab.Api.Client.Models;

namespace Ynab.Api.Client.Mock;

/// <summary>
/// Provides functionality for seeding demo data.
/// </summary>
internal static class Seeder
{
    internal static PlanDetail CreatePlan(string name)
    {
        return new PlanDetail
        {
            Id = Guid.NewGuid(),
            Name = name
        };
    }

    internal static Account CreateAccount(AccountType type, string name, Guid accountId)
    {
        return new Account
        {
            Id = accountId,
            Name = name,
            Type = type,
            OnBudget = type != AccountType.OtherAsset && type != AccountType.OtherLiability,
            Closed = false,
            Balance = 0,
            ClearedBalance = 0,
            UnclearedBalance = 0,
            Deleted = false
        };
    }

    internal static CategoryGroup CreateCategoryGroup(Guid id, string name)
    {
        return new CategoryGroup
        {
            Id = id,
            Name = name,
            Hidden = false,
            Internal = false,
            Deleted = false
        };
    }

    internal static Category CreateCategory(string name, Guid id, Guid groupId, decimal target, TargetOffsetType targetOffset, int cadence, int frequency, int day)
    {
        return new Category
        {
            Id = id,
            Name = name,
            CategoryGroupId = groupId,
            Hidden = false,
            Internal = false,
            Budgeted = 0,
            Activity = 0,
            Balance = 0,
            Deleted = false,
            GoalTarget = target.ToMilliunits(),
            GoalTargetMonth = TargetOffsetToDateOnly(targetOffset),
            GoalCadence = cadence,
            GoalCadenceFrequency = frequency,
            GoalDay = day
        };
    }

    internal static void AddStartingBalance(List<TransactionDetail> transactions, Account account, decimal amount)
    {
        var start = CalcStartDate();
        transactions.Add(
            new()
            {
                Id = $"{account.Id}-starting-balance",
                AccountId = account.Id,
                AccountName = account.Name,
                Date = DateOnly.FromDateTime(start),
                Amount = amount.ToMilliunits(),
                Memo = "Starting Balance",
                Cleared = TransactionClearedStatus.Cleared,
                Approved = true,
                Deleted = false,
                Subtransactions = []
            });
    }

    internal static void AddTransactions(List<TransactionDetail> transactions, Account account, Dictionary<Guid, string> CategoryNames, SeedTransactionModel[] entries)
    {
        var start = CalcStartDate();
        for (var m = 0; m < 12; m++)
        {
            var date = start.AddMonths(m);
            var year = date.Year;
            var month = date.Month;

            foreach (var entry in entries)
            {
                foreach (var day in entry.DaysOfMonth)
                {
                    transactions.Add(new TransactionDetail
                    {
                        Id = $"{month}-{year}-{day}",
                        PayeeName = entry.Payee,
                        Memo = entry.Memo,
                        CategoryId = entry.CategoryId,
                        CategoryName = entry.CategoryId == Guid.Empty ? string.Empty : CategoryNames[entry.CategoryId],
                        AccountId = account.Id,
                        AccountName = account.Name,
                        Date = new DateOnly(year, month, day),
                        Amount = entry.Amount.Randomize(entry.RandomnessPercentage, entry.AllowSignChange).ToMilliunits(),
                        Cleared = TransactionClearedStatus.Cleared,
                        Approved = true,
                        Deleted = false,
                        Subtransactions = []
                    });
                }
            }
        }
    }

    internal static void AddCreditCardPayments(List<TransactionDetail> transactions, Account creditCardAccount, Account paymentAccount)
    {
        var start = CalcStartDate();
        for (var m = 0; m < 12; m++)
        {
            var date = start.AddMonths(m);
            var year = date.Year;
            var month = date.Month;

            // Sum up the charges for the month.
            var charges = transactions
                .Where(t => t.AccountId == creditCardAccount.Id && t.Date.Year == year && t.Date.Month == month)
                .Sum(t => t.Amount);

            // Create a payment transaction.
            var paymentDate = new DateOnly(year, month, 28);
            transactions.Add(new TransactionDetail
            {
                Id = $"payment-{month}-{year}",
                PayeeName = $"{creditCardAccount.Name} Payment",
                Memo = "Credit Card Payment",
                CategoryId = Guid.Empty,
                CategoryName = string.Empty,
                AccountId = paymentAccount.Id,
                AccountName = paymentAccount.Name,
                Date = paymentDate,
                Amount = charges,
                Cleared = TransactionClearedStatus.Cleared,
                Approved = true,
                Deleted = false,
                Subtransactions = []
            });

            transactions.Add(new TransactionDetail
            {
                Id = $"payment-credit-{month}-{year}",
                PayeeName = "Credit Card Payment",
                Memo = $"Payment from {paymentAccount.Name}",
                CategoryId = Guid.Empty,
                CategoryName = string.Empty,
                AccountId = creditCardAccount.Id,
                AccountName = creditCardAccount.Name,
                Date = paymentDate,
                Amount = -charges,
                Cleared = TransactionClearedStatus.Cleared,
                Approved = true,
                Deleted = false,
                Subtransactions = []
            });
        }
    }

    private static DateOnly TargetOffsetToDateOnly(TargetOffsetType targetOffset)
    {
        var now = DateOnly.FromDateTime(DateTime.Now);
        var firstOfMonth = new DateOnly(now.Year, now.Month, 1);
        return targetOffset switch
        {
            TargetOffsetType.NextMonth => firstOfMonth.AddMonths(1),
            TargetOffsetType.InSixMonths => firstOfMonth.AddMonths(6),
            TargetOffsetType.InAYear => firstOfMonth.AddMonths(12),
            _ => throw new ArgumentOutOfRangeException(nameof(targetOffset), targetOffset, null)
        };
    }

    private static DateTime CalcStartDate()
    {
        var date = DateTime.Now - new TimeSpan(365 * 12, 0, 0);
        return new DateTime(date.Year, date.Month, 1);
    }
}
