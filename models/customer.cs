namespace models;
public class Customer
{
    public int CustomerId{get; set;}
    public string FullName{get; set;}

    public string Email{get; set;}
    public string PhoneNo {get; set;}
    public Customer(int customerId,string fullName,string email,string phoneNo)
    {
        CustomerId = customerId;
        FullName = fullName;
        Email = email;
        PhoneNo = phoneNo;
    }
    
}