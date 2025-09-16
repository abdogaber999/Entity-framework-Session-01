using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Session01_Solution.ITIModels
{
    internal class Student
    {
        public int Id { get; set; }
        public string? FName { get; set; }
        public string? LName { get; set; }
        public int Age { get; set; }
        public string? Address { get; set; }
        public int Dep_Id { get; set; }




        ////Data Annotations
        
        //[Table("Students")]
        //internal class Student
        //{
        //    [Key]
        //    public int Id { get; set; }

        //    [Column(TypeName = "varchar(50)")]
        //    [Required]
        //    public string FName { get; set; }

        //    [Column(TypeName = "varchar(50)")]
        //    public string? LName { get; set; }

        //    [Range(18, 60)]
        //    public int Age { get; set; }

        //    [Column(TypeName = "varchar(100)")]
        //    public string? Address { get; set; }

        //    public int Dep_Id { get; set; }
        //}
    }
}
