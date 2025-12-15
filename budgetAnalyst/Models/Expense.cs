using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace budgetAnalyst.Models
{
    public class Expense
    {

        // assigned by the database
        public int Id { get; set;}
        public decimal Value { get; set; } = 0;
        [Required]
        public string? Description { get; set; }
        
        // This will display the full date and time
        // The "yyyy-MM-ddTHH:mm" format is often required for the browser's input type="datetime-local" to work correctly
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}", ApplyFormatInEditMode = true)]
        [DataType(DataType.DateTime)]
        public DateTime DateCreated { get; set; } = DateTime.Now;

        // This will display the full date and time
        // The "yyyy-MM-ddTHH:mm" format is often required for the browser's input type="datetime-local" to work correctly
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}", ApplyFormatInEditMode = true)]
        [DataType(DataType.DateTime)]
        // assigned by the database
        public DateTime DateUpdated { get; set; } = DateTime.Now;

    }
}
