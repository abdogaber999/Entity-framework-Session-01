using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Session01_Solution.AirlineModels
{
    internal class Airline
    {
        public int AirlineId { get; set; }
        public string Name { get; set; }
        public string Country { get; set; }
    }

    ////data annotation

    //[Key]
    //    public int AirlineId { get; set; }

    //    [Required]
    //    [MaxLength(100)]
    //    public string Name { get; set; }

    //    [MaxLength(50)]
    //    public string Country { get; set; }
    }
