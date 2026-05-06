using System;


namespace BankManagementSystem.Entities
{
    // in a relation with Branch (1:1)
    // - Each branch has one manager, and each manager manages one branch
    public class Manager
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime HireDate { get; set; }

        public int BranchId { get; set; }
        public Branch Branch { get; set; }
    }
}
