using UserManagementAPI.Models;

namespace UserManagementAPI.Data
{
    public static class DatabaseSeeder
    {
        public static void SeedData(ApplicationDbContext context)
        {
            if (!context.Users.Any())
            {
                var users = new List<User>
                {
                    new User
                    {
                        FirstName = "John",
                        LastName = "Doe",
                        Email = "john.doe@example.com",
                        Password = "Password123!",
                        PhoneNumber = "+1234567890",
                        Department = "IT",
                        CreatedAt = DateTime.UtcNow,
                        IsActive = true
                    },
                    new User
                    {
                        FirstName = "Jane",
                        LastName = "Smith",
                        Email = "jane.smith@example.com",
                        Password = "Password123!",
                        PhoneNumber = "+1234567891",
                        Department = "HR",
                        CreatedAt = DateTime.UtcNow,
                        IsActive = true
                    },
                    new User
                    {
                        FirstName = "Bob",
                        LastName = "Johnson",
                        Email = "bob.johnson@example.com",
                        Password = "Password123!",
                        PhoneNumber = "+1234567892",
                        Department = "Finance",
                        CreatedAt = DateTime.UtcNow,
                        IsActive = true
                    }
                };

                context.Users.AddRange(users);
                context.SaveChanges();
            }
        }
    }
}
