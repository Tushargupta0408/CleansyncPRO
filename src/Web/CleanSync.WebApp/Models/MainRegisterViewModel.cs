namespace CleanSync.WebApp.Models
{
    public class MainRegisterViewModel
{
    public CustomerViewModel Customer { get; set; }
    public WorkerViewModel Worker { get; set; }
}

public class CustomerViewModel
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    // Add other fields as needed
}

public class WorkerViewModel
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    // Add other fields as needed
}
}
