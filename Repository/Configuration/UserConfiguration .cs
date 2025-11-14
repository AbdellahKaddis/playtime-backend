using Entities.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Repository.Configuration;
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        var passwordHash = "AQAAAAIAAYagAAAAEMm4CJSKYdwlBSA6Iion76F2crKoZFY9Ef4MonZKOeH12XCkL7PQhf6ulwrnk5nGIw==";// Admin@123

        builder.HasData(
            new User
            {
                Id = "b1c3f47a-9d2e-4d6f-abc9-1234567890ab",
                FullName = "Abdellah Kaddis",
                UserName = "admin@site.com",
                NormalizedUserName = "ADMIN@SITE.COM",
                Email = "admin@site.com",
                NormalizedEmail = "ADMIN@SITE.COM",
                EmailConfirmed = true,
                PasswordHash = passwordHash, 
                SecurityStamp = string.Empty,
                ConcurrencyStamp = "a1b2c3d4-e5f6-7890-abcd-1234567890ef",
            }
        );
    }
}
