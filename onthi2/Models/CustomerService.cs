namespace onthi2.Models
{
    public class CustomerService
    {
        public static List<Customer> customers = new List<Customer>
        {
            new Customer { Id = 1, Name = "John Doe", Age = 30, Email = "abc@gmail.com", Phone = "1234567890", Birthday = new DateTime(1993, 1, 1) },
            new Customer { Id = 2, Name = "Jane Smith", Age = 25, Email = "gbc@gmail.com", Phone = "0987654321", Birthday = new DateTime(1998, 5, 15) },
            new Customer { Id = 3, Name = "Alice Johnson", Age = 28, Email = "abcde@gmail.com", Phone = "5555555555", Birthday = new DateTime(1995, 3, 10) },
        };
        public List<Customer> GetAllCustomers()
        {
            return customers.OrderByDescending(x=>x.Age).ToList();
        }
        public void add(Customer customer)
        {
            customer.Id=customers.Any()?customers.Max(c=>c.Id)+1:1;
            customers.Add(customer);
        }
        public void delete(int id)
        {
            var customer = customers.FirstOrDefault(c => c.Id == id);
            if (customer != null)
            {
                customers.Remove(customer);
            }
        }
        public Customer? GetCustomerById(int id)
        {
            return customers.FirstOrDefault(c => c.Id == id);
        }
        public void update(Customer customer)
        {
            var item=GetCustomerById(customer.Id);
            if(item!=null)
            {
                item.Name=customer.Name;
                item.Age=customer.Age;
                item.Email=customer.Email;
                item.Phone=customer.Phone;
                item.Birthday=customer.Birthday;
            }
        }
    }
}
