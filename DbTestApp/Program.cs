using DbTestApp.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;


class Program
{
    static async Task Main()
    {
        using var db = new AppDbContext();
        await db.Database.MigrateAsync();

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n=== User Management Menu ===");
            Console.WriteLine("1 - Create User");
            Console.WriteLine("2 - List All Users");
            Console.WriteLine("3 - Update User");
            Console.WriteLine("4 - Delete User");
            Console.WriteLine("5 - Search by Email");
            Console.WriteLine("6 - List Users by Grade");
            Console.WriteLine("7 - List Users by Age");
            Console.WriteLine("0 - Exit");
            Console.Write("Choose option: ");

            var input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    await CreateUser(db);
                    break;
                case "2":
                    await ListUsers(db);
                    break;
                case "3":
                    await UpdateUser(db);
                    break;
                case "4":
                    await DeleteUser(db);
                    break;
                case "5":
                    await SearchUserByEmail(db);
                    break;
                case "6":
                    await ListUsersSortedByGrade(db);
                    break;
                case "7":
                    await ListUsersSortedByAge(db);
                    break;

                case "0":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Invalid option. Try again.");
                    break;
            }
        }
    }

    static bool IsValidEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }

    // CREATE user
    static async Task CreateUser(AppDbContext db)
    {
        Console.Write("Enter name: ");
        string name = Console.ReadLine() ?? string.Empty;

        Console.Write("Enter age: ");
        int age = int.TryParse(Console.ReadLine(), out var a) ? a : 0;

        Console.Write("Enter grade: ");
        int grade = int.TryParse(Console.ReadLine(), out var g) ? g : 0;

        string email = string.Empty;
        while (true)
        {
            Console.Write("Enter email: ");
            string input = Console.ReadLine() ?? string.Empty;

            if (IsValidEmail(input))
            {
                email = input;
                break;
            }
            else
            {
                Console.WriteLine("❌ Invalid email format. Try again.");
            }
        }

        var user = new User
        {
            Name = name,
            Age = age,
            Grade = grade,
            Email = email
            // CreatedAt auto-set
        };

        db.Users.Add(user);
        await db.SaveChangesAsync();
        Console.WriteLine("✅ User created successfully!");
    }


    // READ all users
    static async Task ListUsers(AppDbContext db)
    {
        var users = await db.Users.ToListAsync();
        foreach (var user in users)
        {
            Console.WriteLine(
                $"ID: {user.Id}, Name: {user.Name}, Age: {user.Age}, " +
                $"Grade: {user.Grade}, Email: {user.Email}, CreatedAt: {user.CreatedAt}");
        }
    }

    // UPDATE user
    static async Task UpdateUser(AppDbContext db)
    {
        Console.Write("Enter user ID to update: ");
        if (int.TryParse(Console.ReadLine(), out var id))
        {
            var user = await db.Users.FindAsync(id);
            if (user != null)
            {
                Console.Write("Enter new name (leave empty to skip): ");
                var name = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(name)) user.Name = name;

                Console.Write("Enter new age (leave empty to skip): ");
                var ageStr = Console.ReadLine();
                if (int.TryParse(ageStr, out var age)) user.Age = age;

                Console.Write("Enter new grade (leave empty to skip): ");
                var gradeStr = Console.ReadLine();
                if (int.TryParse(gradeStr, out var grade)) user.Grade = grade;

                Console.Write("Enter new email (leave empty to skip): ");
                var emailStr = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(emailStr))
                {
                    if (IsValidEmail(emailStr))
                    {
                        user.Email = emailStr;
                    }
                    else
                    {
                        Console.WriteLine("❌ Invalid email format. Email not updated.");
                    }
                }

                await db.SaveChangesAsync();
                Console.WriteLine("✅ User updated successfully!");
            }
            else
            {
                Console.WriteLine("❌ User not found.");
            }
        }
        else
        {
            Console.WriteLine("❌ Invalid ID.");
        }
    }


    // DELETE user
    static async Task DeleteUser(AppDbContext db)
    {
        Console.Write("Enter user ID to delete: ");
        if (int.TryParse(Console.ReadLine(), out var id))
        {
            var user = await db.Users.FindAsync(id);
            if (user != null)
            {
                db.Users.Remove(user);
                await db.SaveChangesAsync();
                Console.WriteLine("🗑 User deleted successfully!");
            }
            else
            {
                Console.WriteLine("❌ User not found.");
            }
        }
    }
    // SEARCH user by Email
    static async Task SearchUserByEmail(AppDbContext db)
    {
        Console.Write("Enter email to search: ");
        var email = Console.ReadLine();

        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == email);

        if (user == null)
            Console.WriteLine("⚠ User not found.");
        else
            Console.WriteLine($"ID: {user.Id}, Name: {user.Name}, Age: {user.Age}, Grade: {user.Grade}, CreatedAt: {user.CreatedAt}, Email: {user.Email}");
    }

    // LIST users sorted by Grade
    static async Task ListUsersSortedByGrade(AppDbContext db)
    {
        var users = await db.Users.OrderByDescending(u => u.Grade).ToListAsync();

        foreach (var user in users)
            Console.WriteLine($"ID: {user.Id}, Name: {user.Name}, Grade: {user.Grade}");
    }

    // LIST users sorted by Age
    static async Task ListUsersSortedByAge(AppDbContext db)
    {
        var users = await db.Users.OrderBy(u => u.Age).ToListAsync();

        foreach (var user in users)
            Console.WriteLine($"ID: {user.Id}, Name: {user.Name}, Age: {user.Age}");
    }

}
