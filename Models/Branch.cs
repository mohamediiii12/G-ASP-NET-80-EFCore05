namespace G_ASP_NET_80_EFCore05.Models;

public class Branch
{
    public string Code { get; set; } = string.Empty;       
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;

    public Manager? Manager { get; set; }

    public List<Account> Accounts { get; set; } = new();
}
