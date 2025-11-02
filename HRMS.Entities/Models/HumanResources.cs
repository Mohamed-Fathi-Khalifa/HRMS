using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS.Entities.Models;

public class HumanResources
{
    [Key]
    public int HRID { get; set; }

    [ForeignKey("Employee")]
    public int? EmployeeID { get; set; }

    public Employee? Employee { get; set; } 


}
