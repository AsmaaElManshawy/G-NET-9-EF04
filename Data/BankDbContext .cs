using BankManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankManagementSystem.Data
{
    public class BankDbContext : DbContext
    {
         //DbSets for each entity
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Manager> Managers { get; set; }
        public DbSet<CustomerAccount> CustomerAccounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        // Configuring the connection string
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer("Server=.;Database=BankDB;Trusted_Connection=True;TrustServerCertificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            #region 1-1 Relationships between Branch and Manager

            // 1- Branch - Manager (1:1)
            modelBuilder.Entity<Branch>()
             .HasOne(b => b.Manager)
             .WithOne(m => m.Branch)
             .HasForeignKey<Manager>(m => m.BranchId);

            #endregion

            #region 1-M Relationships between Branch and Account

            // 2- Branch - Account (1:M)
            modelBuilder.Entity<Account>()
             .HasOne(a => a.Branch)
             .WithMany(b => b.Accounts)
             .HasForeignKey(a => a.BranchId);

            #endregion

            #region 1-M Relationships between Account and Transaction

            // 3- Account - Transaction (1:M)
            modelBuilder.Entity<Transaction>()
           .HasOne(t => t.Account)
           .WithMany(a => a.Transactions)
           .HasForeignKey(t => t.AccountId);

            #endregion

            #region M-M Relationship between Customer and Account using CustomerAccount

            // 4- CustomerAccount (M:M)
            // Composite key for CustomerAccount
            modelBuilder.Entity<CustomerAccount>()
            .HasKey(ca => new { ca.CustomerId, ca.AccountId });

            // Relationships for CustomerAccount with Customer
            modelBuilder.Entity<CustomerAccount>()
            .HasOne(ca => ca.Customer)
            .WithMany(c => c.CustomerAccounts)
            .HasForeignKey(ca => ca.CustomerId);

            // Relationships for CustomerAccount with Account
            modelBuilder.Entity<CustomerAccount>()
           .HasOne(ca => ca.Account)
           .WithMany(a => a.CustomerAccounts)
           .HasForeignKey(ca => ca.AccountId);

            #endregion

            #region Shadow Property

            // Shadow Property (Audit)
            modelBuilder.Entity<Account>()
                .Property<DateTime>("CreatedAt")
                .HasDefaultValueSql("GETDATE()");

            // Shadow Property (Audit) for customer
            modelBuilder.Entity<Customer>()
                .Property<DateTime>("CreatedAt")
                .HasDefaultValueSql("GETDATE()");

            #endregion

            // Part 02: Seeding Data
            #region Seeding Data

            //  Seeding data
            modelBuilder.Entity<Branch>().HasData(
            new Branch { Id = 1, Name = "Main Branch", Code = "B001", Address = "Cairo", PhoneNumber = "0100000000" },
            new Branch { Id = 2, Name = "Alex Branch", Code = "B002", Address = "Alexandria", PhoneNumber = "0111111111" }
            );

            modelBuilder.Entity<Manager>().HasData(
                new Manager { Id = 1, FullName = "Ahmed Ali", Email = "ahmed@mail.com", PhoneNumber = "0123456789", HireDate = DateTime.Now, BranchId = 1 },
                new Manager { Id = 2, FullName = "Sara Mohamed", Email = "sara@mail.com", PhoneNumber = "0198765432", HireDate = DateTime.Now, BranchId = 2 }
            );

            #endregion


        }
    }
}
