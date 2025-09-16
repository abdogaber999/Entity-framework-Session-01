using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Session01_Solution.ITIModels
{
    internal class Instructor
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public decimal Bouns { get; set; }
        public decimal Salary { get; set; }
        public decimal Hour_Rate { get; set; }
        public int Dep_Id { get; set; }
    }

    ////Data Annotations
    
    //[Table("Instructors")]
    //internal class Instructor
    //{
    //    [Key]
    //    public int Id { get; set; }

    //    [Column(TypeName = "varchar(100)")]
    //    [Required]
    //    public string Name { get; set; }

    //    [Column(TypeName = "varchar(200)")]
    //    public string? Address { get; set; }

    //    [Column(TypeName = "decimal(10,2)")]
    //    public decimal Bouns { get; set; }

    //    [Column(TypeName = "decimal(10,2)")]
    //    public decimal Salary { get; set; }

    //    [Column(TypeName = "decimal(5,2)")]
    //    public decimal Hour_Rate { get; set; }

    //    public int Dep_Id { get; set; }
    //}
}
