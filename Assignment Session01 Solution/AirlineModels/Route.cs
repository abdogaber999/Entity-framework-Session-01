using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Session01_Solution.AirlineModels
{
    internal class Route
    {
        public int Id { get; set; }
        public int Distance { get; set; }
        public string Destination { get; set; }
        public string Origin { get; set; }
        public string Classification { get; set; }
    }

    //data annotation   

    //[Key]
    //    public int Id { get; set; }

    //    [Required]
    //    public int Distance { get; set; }

    //    [Required]
    //    [MaxLength(100)]
    //    public string Destination { get; set; }

    //    [Required]
    //    [MaxLength(100)]
    //    public string Origin { get; set; }

    //    [MaxLength(50)]
    //    public string Classification { get; set; }
    }
