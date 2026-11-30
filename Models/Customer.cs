namespace G_ASP_NET_80_EFCore05.Models;

public class Customer
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string NationalId { get; set; } = string.Empty;
    public CustomerType CustomerType { get; set; }

    public List<CustomerAccount> CustomerAccounts { get; set; } = new();
}
