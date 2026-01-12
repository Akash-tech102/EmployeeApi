using System.Security.Cryptography.X509Certificates;

namespace WebApplication1.Controllers.Models
{
    public class Employee
    {
        public int EmpId { get; set; }
        public string Name { get; set; } = "";
        public string Department { get; set; } = "";
        public int Salary { get; set; }
    }
}
