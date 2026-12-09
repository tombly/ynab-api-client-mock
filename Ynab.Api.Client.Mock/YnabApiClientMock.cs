using Ynab.Api.Client.Enums;
using Ynab.Api.Client.Models;
using Ynab.Api.Client.Responses;

namespace Ynab.Api.Client.Mock;

/// <summary>
/// A mock implementation of the YNAB API client.
/// </summary>
public class YnabApiClientMock : IYnabApiClient
{
    private readonly Seed _seed;

    public YnabApiClientMock()
    {
        _seed = new Seed();
        _seed.Populate();
    }

    public string BaseUrl { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

    public Task<UserResponse> GetUserAsync(CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// Returns a list of all plans. The includeAccounts parameter is not
    /// currently supported.
    /// </summary>
    public Task<PlanSummaryResponse> GetPlansAsync(bool? includeAccounts = null, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(new PlanSummaryResponse
        {
            Plans = [_seed.PlanDetail]
        });
    }

    public Task<PlanDetailResponse> GetPlanByIdAsync(string planId, long? lastKnowledgeOfServer = null, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(new PlanDetailResponse
        {
            Plan = _seed.PlanDetail,
            ServerKnowledge = 0
        });
    }

    public Task<PlanSettingsResponse> GetPlanSettingsByIdAsync(string planId, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<AccountsResponse> GetAccountsAsync(string planId, long? lastKnowledgeOfServer = null, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(new AccountsResponse
        {
            Accounts = _seed.PlanDetail.Accounts!,
            ServerKnowledge = 0
        });
    }

    public Task<AccountResponse> CreateAccountAsync(string planId, PostAccountWrapper body, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<AccountResponse> GetAccountByIdAsync(string planId, Guid accountId, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<CategoriesResponse> GetCategoriesAsync(string planId, long? lastKnowledgeOfServer = null, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<SaveCategoryResponse> CreateCategoryAsync(string planId, PostCategoryWrapper body, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<CategoryResponse> GetCategoryByIdAsync(string planId, string categoryId, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<SaveCategoryResponse> UpdateCategoryAsync(string planId, string categoryId, PatchCategoryWrapper body, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<CategoryResponse> GetMonthCategoryByIdAsync(string planId, DateOnly month, string categoryId, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<SaveCategoryResponse> UpdateMonthCategoryAsync(string planId, DateOnly month, string categoryId, PatchMonthCategoryWrapper body, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<SaveCategoryGroupResponse> CreateCategoryGroupAsync(string planId, PostCategoryGroupWrapper body, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<SaveCategoryGroupResponse> UpdateCategoryGroupAsync(string planId, string categoryGroupId, PatchCategoryGroupWrapper body, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<PayeesResponse> GetPayeesAsync(string planId, long? lastKnowledgeOfServer = null, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<SavePayeeResponse> CreatePayeeAsync(string planId, PostPayeeWrapper body, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<PayeeResponse> GetPayeeByIdAsync(string planId, string payeeId, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<SavePayeeResponse> UpdatePayeeAsync(string planId, string payeeId, PatchPayeeWrapper body, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<SavePayeeResponse> DeletePayeeAsync(string planId, string payeeId, Guid? replacementPayeeId = null, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<PayeeLocationsResponse> GetPayeeLocationsAsync(string planId, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<PayeeLocationResponse> GetPayeeLocationByIdAsync(string planId, string payeeLocationId, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<PayeeLocationsResponse> GetPayeeLocationsByPayeeAsync(string planId, string payeeId, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<MonthSummariesResponse> GetPlanMonthsAsync(string planId, long? lastKnowledgeOfServer = null, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<MonthDetailResponse> GetPlanMonthAsync(string planId, DateOnly month, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<MoneyMovementsResponse> GetMoneyMovementsAsync(string planId, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<MoneyMovementsResponse> GetMoneyMovementsByMonthAsync(string planId, DateOnly month, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<MoneyMovementGroupsResponse> GetMoneyMovementGroupsAsync(string planId, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<MoneyMovementGroupsResponse> GetMoneyMovementGroupsByMonthAsync(string planId, DateOnly month, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<TransactionsResponse> GetTransactionsAsync(string planId, DateOnly? sinceDate = null, DateOnly? untilDate = null, TransactionFilterType? type = null, long? lastKnowledgeOfServer = null, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(new TransactionsResponse
        {
            Transactions = _seed.Transactions,
            ServerKnowledge = 0
        });
    }

    public Task<SaveTransactionsResponse> CreateTransactionAsync(string planId, PostTransactionsWrapper body, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<SaveTransactionsResponse> UpdateTransactionsAsync(string planId, PatchTransactionsWrapper body, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<TransactionsImportResponse> ImportTransactionsAsync(string planId, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<TransactionResponse> GetTransactionByIdAsync(string planId, string transactionId, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<TransactionResponse> UpdateTransactionAsync(string planId, string transactionId, PutTransactionWrapper body, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<TransactionResponse> DeleteTransactionAsync(string planId, string transactionId, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<TransactionsResponse> GetTransactionsByAccountAsync(string planId, string accountId, DateOnly? sinceDate = null, DateOnly? untilDate = null, TransactionFilterType? type = null, long? lastKnowledgeOfServer = null, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<HybridTransactionsResponse> GetTransactionsByCategoryAsync(string planId, string categoryId, DateOnly? sinceDate = null, DateOnly? untilDate = null, TransactionFilterType? type = null, long? lastKnowledgeOfServer = null, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<HybridTransactionsResponse> GetTransactionsByPayeeAsync(string planId, string payeeId, DateOnly? sinceDate = null, DateOnly? untilDate = null, TransactionFilterType? type = null, long? lastKnowledgeOfServer = null, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<TransactionsResponse> GetTransactionsByMonthAsync(string planId, string month, DateOnly? sinceDate = null, DateOnly? untilDate = null, TransactionFilterType? type = null, long? lastKnowledgeOfServer = null, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<ScheduledTransactionsResponse> GetScheduledTransactionsAsync(string planId, long? lastKnowledgeOfServer = null, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<ScheduledTransactionResponse> CreateScheduledTransactionAsync(string planId, PostScheduledTransactionWrapper body, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<ScheduledTransactionResponse> GetScheduledTransactionByIdAsync(string planId, string scheduledTransactionId, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<ScheduledTransactionResponse> UpdateScheduledTransactionAsync(string planId, string scheduledTransactionId, PutScheduledTransactionWrapper body, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<ScheduledTransactionResponse> DeleteScheduledTransactionAsync(string planId, string scheduledTransactionId, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
