using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Session01_Solution.ITIModels
{
    internal class Topic
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }

    ////Data Annotations

    //[Table("Topics")]
    //internal class Topic
    //{
    //    [Key]
    //    public int Id { get; set; }

    //    [Column(TypeName = "varchar(100)")]
    //    [Required]
    //    public string Name { get; set; }
    //}
}
