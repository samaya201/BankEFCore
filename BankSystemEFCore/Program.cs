using BankSystemEFCore.Context;

namespace BankSystemEFCore;

internal class Program
{
    static void Main(string[] args)
    {
        var context = new AppDbContext();

        /*var create = Create(context, "Personal Loan", "A loan for personal use.");
        Console.WriteLine(create);*/
        /*var creditTypes = GetAll(context,0,1);
        foreach (var creditType in creditTypes)
        {
            Console.WriteLine($"Id: {creditType.Id}, Name: {creditType.Name}, Description: {creditType.Description}");
        }*/
        /*var creditType = GetById(context, 1);
        Console.WriteLine($"Id: {creditType.Id}, Name: {creditType.Name}, Description: {creditType.Description}");*/

        /*var update = Update(context, 1, "Updated Loan", "An updated description.");
        Console.WriteLine(update);*/

      /*  var delete = Delete(context, 1);
        Console.WriteLine(delete);*/


    }
    //CreditType
    static string Create(AppDbContext context, string name, string description)
    {

        var creditType = new Models.CreditType
        {
            Name = name,
            Description = description
        };
        context.Add(creditType);

        var result = context.SaveChanges();
        if (result > 0)
        {
            return "Credit Type created successfully.";
        }
        else
        {
            return "Failed to create Credit Type.";
        }
    }

    static List<Models.CreditType> GetAll(AppDbContext context, int page, int size)
    {
        var query = context.CreditTypes.AsQueryable();
        return query.Skip(page * size).Take(size).ToList();

    }

    static Models.CreditType GetById(AppDbContext context, int id)
    {
        var type = context.CreditTypes.FirstOrDefault(ct => ct.Id == id);
        if (type is null) throw new Exception("Credit Type not found.");
        return type;
    }

    static string Update(AppDbContext context, int id, string name, string description)
    {
        var creditType = context.CreditTypes.FirstOrDefault(ct => ct.Id == id);
        if (creditType is null) return "Credit Type not found.";
        creditType.Name = name;
        creditType.Description = description;
        var result = context.SaveChanges();
        if (result > 0)
        {
            return "Credit Type updated successfully.";
        }
        else
        {
            return "Failed to update Credit Type.";
        }

    }

    static string Delete(AppDbContext context, int id)

    {
        var creditType = context.CreditTypes.FirstOrDefault(ct => ct.Id == id);
        if (creditType is null) return "Credit Type not found.";
        context.CreditTypes.Remove(creditType);
        var result = context.SaveChanges();
        if (result > 0)
        {
            return "Credit Type deleted successfully.";
        }
        else
        {
            return "Failed to delete Credit Type.";
        }
    }
    
    //Credit
    static string CreateCredit(AppDbContext context, double duration, double percentage,double amount,int creditTypeId)
    {

        var credit = new Models.Credit
        {
            Duration = duration,
            Percentage = percentage,
            Amount=amount,
            CreditTypeId= creditTypeId
        };
        context.Add(credit);

        var result = context.SaveChanges();
        if (result > 0)
        {
            return "Credit  created successfully.";
        }
        else
        {
            return "Failed to create Credit .";
        }
    }
    static List<Models.Credit> GetAllCredit(AppDbContext context, int page, int size)
    {
        var query = context.Credits.AsQueryable();
        return query.Skip(page * size).Take(size).ToList();

    }
    static Models.Credit GetByIdCredit(AppDbContext context, int id)
    {
        var type = context.Credits.FirstOrDefault(ct => ct.Id == id);
        if (type is null) throw new Exception("Credit  not found.");
        return type;
    }
    static string DeleteCredit(AppDbContext context, int id)

    {
        var credit = context.Credits.FirstOrDefault(ct => ct.Id == id);
        if (credit is null) return "Credit Type not found.";
        context.Credits.Remove(credit);
        var result = context.SaveChanges();
        if (result > 0)
        {
            return "Credit Type deleted successfully.";
        }
        else
        {
            return "Failed to delete Credit Type.";
        }
    }
    static string UpdateCredit(AppDbContext context, int id, double duration, double percentage, double amount, int creditTypeId)
    {
        var credit = context.Credits.FirstOrDefault(ct => ct.Id == id);
        if (credit is null) return "Credit Type not found.";
        credit.Duration = duration;
        credit.Percentage = percentage;
        credit.Amount = amount;
        credit.CreditTypeId = creditTypeId;
        var result = context.SaveChanges();
        if (result > 0)
        {
            return "Credit Type updated successfully.";
        }
        else
        {
            return "Failed to update Credit Type.";
        }

    }
    
    //Customer
    static string CreateCustomer(AppDbContext context, string firstName, string lastName, string email, string phoneNumber, string password,double salary)
    {

        var customer = new Models.Customer
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            PhoneNumber = phoneNumber,
            Password = password,
            Salary = salary


        };
        context.Add(customer);

        var result = context.SaveChanges();
        if (result > 0)
        {
            return "Credit  created successfully.";
        }
        else
        {
            return "Failed to create Credit .";
        }
    }
    static List<Models.Customer> GetAllCustomer(AppDbContext context, int page, int size)
    {
        var query = context.Customers.AsQueryable();
        return query.Skip(page * size).Take(size).ToList();

    }
    static Models.Customer GetByIdCustomer(AppDbContext context, int id)
    {
        var type = context.Customers.FirstOrDefault(ct => ct.Id == id);
        if (type is null) throw new Exception("Credit  not found.");
        return type;
    }
    static string DeleteCustomer(AppDbContext context, int id)

    {
        var customer = context.Customers.FirstOrDefault(ct => ct.Id == id);
        if (customer is null) return "Credit Type not found.";
        context.Customers.Remove(customer);
        var result = context.SaveChanges();
        if (result > 0)
        {
            return "Credit Type deleted successfully.";
        }
        else
        {
            return "Failed to delete Credit Type.";
        }
    }
    static string UpdateCredit(AppDbContext context, int id, string firstName, string lastName, string email, string phoneNumber, string password, double salary)
    {
        var credit = context.Customers.FirstOrDefault(ct => ct.Id == id);
        if (credit is null) return "Credit Type not found.";
        credit.FirstName = firstName;
        credit.LastName = lastName;
        credit.Email = email;
        credit.PhoneNumber = phoneNumber;
        credit.Password = password;
        credit.Salary = salary;
        var result = context.SaveChanges();
        if (result > 0)
        {
            return "Credit Type updated successfully.";
        }
        else
        {
            return "Failed to update Credit Type.";
        }

    }

}
