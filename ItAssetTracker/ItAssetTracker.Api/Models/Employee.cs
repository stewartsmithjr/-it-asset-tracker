namespace ItAssetTracker.Api.Models
{
    public class Employee
    {
        public int employeeId { get; set; }
        public string name { get; set; }
        public string email { get; set; }

        public string department { get; set; }

        public Role role { get; set; }

        
        public Employee(string name, string email, string department, Role role)
        {
            this.employeeId = employeeId;
            this.name = name;
            this.email = email;
            this.department = department;
            this.role = role;
        }
        public Employee()
        {
            // Parameterless constructor for EF Core
        }


    }
}
