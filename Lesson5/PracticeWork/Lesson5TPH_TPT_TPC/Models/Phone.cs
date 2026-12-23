using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

using System.Text;

namespace Lesson5TPH_TPT_TPC.Models
{

    [Table("Phone")]
    public class Phone : Device
    {

        public string Phonenumber { get; set; } = "None";
        public override string ToString()
        {
            return $"{Name} {Company} {Price}";
        }

    }
}
