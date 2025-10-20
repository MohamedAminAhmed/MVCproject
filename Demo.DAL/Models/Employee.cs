using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DAL.Models
{
    public class Employee
    {
        public int Id { get; set; } //PK
        [Required]
        [MaxLength(50)]
       
        public string Name { get; set; }

   
        public int? Age { get; set; }

       public string Address { get; set; }
      
        public Decimal Salary { get; set; } 
        public bool IsActive { get; set; }
       
        public string Email { get; set; }
       
        public string PhoneNumber { get; set; }
        public DateTime Hiredate { get; set; }
        public DateTime CreationDate { get; set; } = DateTime.Now;
        public string ImageName { get; set; }
        [ForeignKey("Departement")]
        public int? DepartementId { get; set; }

        public Departement Department { get; set; }



    }
}
