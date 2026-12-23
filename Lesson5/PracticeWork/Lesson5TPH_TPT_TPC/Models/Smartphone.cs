using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Lesson5TPH_TPT_TPC.Models
{
    [Table("Smart")]
    public class Smartphone :Phone
    {
        public string OS { get; set; } = default!;
        public override string ToString()
        {
            return base.ToString() +$" {OS}";
        }


    }
}
