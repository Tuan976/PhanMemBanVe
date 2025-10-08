using PhanMemBanVe.Entities;
using System.Data.Entity;

namespace PhanMemBanVe.Data
{
    public class TicketManagementContext : DbContext
    {
        public TicketManagementContext() : base("name=TicketManagementContext")
        {
        }

        // DbSet for User table
        public DbSet<User> Users { get; set; }
    }
}