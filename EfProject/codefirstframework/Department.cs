using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace codefirstframework
{
    public class Department
    {
        [Key]
        public int DeptID { get; set; }
        [Required]
        [RegularExpression("^(Finance|HR)$", ErrorMessage = "Department must be Finance or HR")]
        [MaxLength(20)]
        public  string DepartementName{ get; set; }
        [MaxLength(20)]
        public string  Manager{ get; set; }
        [Timestamp]
        public byte[] DepartmentEdit { get; set; }

        public ICollection<Employee> Employees { get; set; }
    }

    public class Employee
    {
        [Key]
        [RegularExpression(@"^E\d{3}$", ErrorMessage = "EmpID must start with E followed by 3 digits")]
        [MaxLength(10)]
        public string EmpID { get; set; }

        [MaxLength(20)]
        public string EmpName { get; set; }

        [ForeignKey("Department")]
        public int DeptID { get; set; }

        [Range(50000, 150000, ErrorMessage = "Salary must be between 50000 and 150000")]
        public int Salary { get; set; }

        public DateTime DOB { get; set; }

        public Department Department { get; set; }
    }






}


