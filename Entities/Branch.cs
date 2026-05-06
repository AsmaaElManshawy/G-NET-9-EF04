

namespace BankManagementSystem.Entities
{
    // in a relation with Manager (1:1)
    // - Each branch has one manager, and each manager manages one branch
    // in a relation with Account (1:M)
    // - Each account belongs to one branch, but a branch can have many accounts
    public class Branch
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }

        // Navigation
        public Manager Manager { get; set; }
        public ICollection<Account> Accounts { get; set; }
    }
}
