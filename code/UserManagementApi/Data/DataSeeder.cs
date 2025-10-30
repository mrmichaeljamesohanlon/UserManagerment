using System;
using System.Linq;
using System.Collections.Generic;

namespace UserManagementApi.Data
{
    public static class DataSeeder
    {
        public static void SeedUsers(AppDbContext context)
        {
            if (context.Users.Any()) return;

            var users = Enumerable.Range(1, 100).Select(i => new User
            {
                Id = Guid.NewGuid(),
                Username = $"user{i}",
                Email = $"user{i}@example.com",
                Password = BCrypt.Net.BCrypt.HashPassword($"Password123!{i}"),
                FirstName = $"First{i}",
                LastName = $"Last{i}",
                CreatedAt = DateTime.UtcNow.AddMinutes(-i),
                LastLoginAt = null
            }).ToList();

            context.Users.AddRange(users);
            context.SaveChanges();
        }
    }
}

