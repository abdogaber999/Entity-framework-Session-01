using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Session01_Solution.AirlineModels
{
    internal class Aircraft
    {
        public int AircraftId { get; set; }
        public string Model { get; set; }
        public int Capacity { get; set; }
    }

    ////data annotations

    //[Key]
    //    public int AircraftId { get; set; }

    //    [Required]
    //    [MaxLength(50)]
    //    public string Model { get; set; }

    //    [Required]
    //    public int Capacity { get; set; }
    //
 }
