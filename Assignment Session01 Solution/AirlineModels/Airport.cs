using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Session01_Solution.AirlineModels
{
    internal class Airport
    {
        public int AirportId { get; set; }
        public string Name { get; set; }
        public string City { get; set; }
    }

    ////data annotation

    //[Key]
    //    public int AirportId { get; set; }

    //    [Required]
    //    [MaxLength(100)]
    //    public string Name { get; set; }

    //    [MaxLength(50)]
    //    public string City { get; set; }
    }
