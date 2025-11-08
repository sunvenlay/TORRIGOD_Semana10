using Microsoft.EntityFrameworkCore;
using System;

namespace TORRIGOD.Models
{
    public class Context : DbContext
    {
        public Context(DbContextOptions<Context> options) : base(options)
        {
        }

        public DbSet<Customers> Customerss { get; set; }
        public DbSet<Products> Productss { get; set; }

    }
}
