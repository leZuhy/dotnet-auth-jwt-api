using JWT_Web_API.Entities;
using Microsoft.EntityFrameworkCore;

namespace JWT_Web_API.Data
{
    public class UserDbContext(DbContextOptions<UserDbContext> options) : DbContext(options)
    {
        public DbSet<User> Users { get; set; }
    }
}
