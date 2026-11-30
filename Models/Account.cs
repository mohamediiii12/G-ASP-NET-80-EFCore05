namespace G_ASP_NET_80_EFCore05.Models;

public class Account
{
    public string AccountNumber { get; set; } = string.Empty;  
    public decimal CurrentBalance { get; set; }
    public AccountType AccountType { get; set; }
    public DateTime OpeningDate { get; set; }
    public string BranchCode { get; set; } = string.Empty;
    public Branch Branch { get; set; } = null!;
    public List<CustomerAccount> CustomerAccounts { get; set; } = new();
    public List<Transaction> Transactions { get; set; } = new();
}
