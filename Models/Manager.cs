namespace G_ASP_NET_80_EFCore05.Models;

public class Manager
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime HireDate { get; set; }

    public string BranchCode { get; set; } = string.Empty;
    public Branch Branch { get; set; } = null!;
}
