using System;
class Customer
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public Customer(int id, string name, string email)
    {
        id = Id;
        name = Name;
        email = Email;
    }

}
class Program
{
    static void Main ()
    {
        Customer cust1 = new Customer(1, "John Doe", "john.doe@example.com");
        Customer cust2 = new Customer(2, "Jane Smith", "jane.smith@example.com");

        Console.WriteLine("Customer 1 information:");
        Console.WriteLine("ID:" + cust1.Id);
        Console.WriteLine("Name:" + cust1.Name);
        Console.WriteLine("Email:" + cust1.Email);

        Console.WriteLine("Customer 2 information:");
        Console.WriteLine("ID:" + cust2.Id);
        Console.WriteLine("Name:" + cust2.Name);
        Console.WriteLine("Email:" + cust2.Email);
    }

}
