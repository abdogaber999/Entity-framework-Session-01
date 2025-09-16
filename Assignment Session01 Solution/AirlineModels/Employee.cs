using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Session01_Solution.AirlineModels
{
    internal class Employee
    {
        //data annotations
        [Key]
        public int EmployeeId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [MaxLength(50)]
        public string Job { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Salary { get; set; }

        // Foreign Key
        [ForeignKey("Airline")]
        public int AirlineId { get; set; }
        public Airline Airline { get; set; }
    }
}
