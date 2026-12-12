namespace ItAssetTracker.Api.Models
{
    public class Employee
    {
        private string name;
        private string email;

        private string department;

        private string role;

        public Employee(string name, string email, string department, string role)
        {
            this.name = name;
            this.email = email;
            this.department = department;
            this.role = role;
        }
    }
}
