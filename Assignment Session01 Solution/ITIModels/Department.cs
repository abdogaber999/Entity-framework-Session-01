using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Session01_Solution.ITIModels
{
    internal class Department
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public DateTime Hiring_Date { get; set; }
        public int Ins_Id { get; set; }
    }

    ////Data Annotations

    //[Table("Departments")]
    //internal class Department
    //{
    //    [Key]
    //    public int Id { get; set; }

    //    [Column(TypeName = "varchar(100)")]
    //    [Required]
    //    public string Name { get; set; }

    //    [Column(TypeName = "date")]
    //    public DateTime Hiring_Date { get; set; }

    //    public int Ins_Id { get; set; }
    //}
}
