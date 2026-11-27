namespace EFPRP.TransactionProcessor.Models;

public class Vendor
{
    public string VendorId { get; private set; }

    public string VendorName { get; private set; }

    public string Country { get; private set; }

    public string Email { get; private set; }

    public bool IsActive { get; private set; }


    public Vendor(
        string vendorId,
        string vendorName,
        string country,
        string email,
        bool isActive)
    {
        VendorId = vendorId;
        VendorName = vendorName;
        Country = country;
        Email = email;
        IsActive = isActive;
    }

    public void ActivateVendor()
    {
        IsActive = true;
    }

    public void DeactivateVendor()
    {
        IsActive = false;
    }

    public void DisplayVendorDetails()
    {
        Console.WriteLine($"Vendor ID: {VendorId}");
        Console.WriteLine($"Vendor Name: {VendorName}");
        Console.WriteLine($"Country: {Country}");
        Console.WriteLine($"Email: {Email}");
        Console.WriteLine($"Active: {IsActive}");
    }
}
