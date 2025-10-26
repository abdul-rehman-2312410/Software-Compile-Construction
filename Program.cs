IList<Product> products = new List<Product>
{
    new Product { ProductId = 1, 
        ProductName = "Laptop", 
        Price = 999.99m, 
        Stock = 10, 
        Category = "Electronics" },
    new Product { ProductId = 2, 
        ProductName = "Smartphone", 
        Price = 699.99m, 
        Stock = 25, 
        Category = "Electronics" },
    new Product { ProductId = 3, 
        ProductName = "Desk Chair",
        Price = 89.99m, 
        Stock = 15, 
        Category = "Furniture" },
    new Product { ProductId = 4, 
        ProductName = "Bookcase", 
        Price = 129.99m, Stock = 5, 
        Category = "Furniture" },
    new Product { ProductId = 5, 
        ProductName = "Headphones", 
        Price = 199.99m, Stock = 30, 
        Category = "Electronics" }
};

IList<Employee> employees = new List<Employee>
{
    new Employee { Name = "Alice", 
        Department = "HR", 
        AnnualSalary = 60000, 
        YearsExperience = 5 },
    new Employee { Name = "Bob", 
        Department = "IT",
        AnnualSalary = 80000, 
        YearsExperience = 7 },
    new Employee { Name = "Charlie", 
        Department = "Finance",
        AnnualSalary = 75000, 
        YearsExperience = 6 },
    new Employee { Name = "Diana", 
        Department = "IT",
        AnnualSalary = 90000, 
        YearsExperience = 8 },
    new Employee { Name = "Ethan", 
        Department = "HR",
        AnnualSalary = 65000, 
        YearsExperience = 4 }
};


// Find monthly salaries of highest 3 employees
Console.WriteLine("-- Top 3 Monthly Salaries: --\n");
var topEngineers = employees
    .OrderByDescending(e => e.AnnualSalary)
    .Take(3)
    .Select(e => new {
        e.Name,
        e.AnnualSalary,
        Monthly = e.AnnualSalary / 12
    });

foreach (var engineer in topEngineers)
{
    Console.WriteLine($"Name: {engineer.Name}, " +
        $"Annual Salary: {engineer.AnnualSalary}, " +
        $"Monthly Salary: {engineer.Monthly}");
}

Console.WriteLine("\n-- Next Query --\n");

// Find all products price greater than $100
var query = products
    .Where(p => p.Price > 100)
    .Select(p => new { p.ProductName, p.Price, p.Category });

foreach (var item in query)
{
    Console.WriteLine($"Product: {item.ProductName}, " +
        $"Price: {item.Price}, " +
        $"Category: {item.Category}");
}

// Find all products in stock with greater than 20 items

var inStockQuery = products
    .Select(p => new
        {   
            p.ProductName,
            p.Price,
            p.Category,
            InStock = p.Stock > 20 ? "Yes" : "No"
        }
    );

foreach (var item in inStockQuery)
{
    Console.WriteLine($"Product: {item.ProductName}, " +
        $"Price: {item.Price}, " +
        $"Category: {item.Category}, " +
        $"In Stock: {item.InStock}");
}


// Order Products by Category and then by Price descending
Console.WriteLine("-- Ordered Products: --\n");

var orderedQuery = products
    .OrderBy(p => p.Category)
    .ThenByDescending(p => p.Price)
    .Select(p => new { p.ProductName, p.Price, p.Category });

foreach (var item in orderedQuery)
{
    Console.WriteLine($"Product: {item.ProductName}, " +
        $"Price: {item.Price}, " +
        $"Category: {item.Category} ");
}

//Count products in Electronics category

Console.WriteLine("\n-- Electronics Products Count: --");
var electronicsCount = products
    .Count(p => p.Category == "Electronics");

Console.WriteLine($"\nTotal Electronics Products: {electronicsCount}");

decimal avgPrice = products.Average(p => p.Price);
decimal maxPrice = products.Max(p => p.Price);
decimal minPrice = products.Min(p => p.Price);

Console.WriteLine($"\nAverage Price: {avgPrice}");
Console.WriteLine($"Max Price: {maxPrice}");
Console.WriteLine($"Min Price: {minPrice}");

// Product with highest price

var firstElement = products.OrderByDescending(p => p.Price)
    .First();

Console.WriteLine
    ($"\nProduct with Highest Price: {firstElement.ProductName}, Price: {firstElement.Price}");



var firstElementDefault = products
    .Where(p=> p.Category == "Toys")
    .OrderByDescending(p => p.Price)
    .FirstOrDefault();

Console.WriteLine ($"firstElementDefault : {firstElementDefault}");
Console.WriteLine($"\nFirst or Default Product in Toys Category: " +
    $"{(firstElementDefault == null ? "No Products Found" : firstElementDefault.ProductName)}");


public class Employee
{
    public string Name { get; set; }
    public string Department { get; set; }
    public decimal AnnualSalary { get; set; }
    public int YearsExperience { get; set; }
}


public class Product { 
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public string Category { get; set; }
}

