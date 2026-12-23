using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Lesson5TPH_TPT_TPC.Models
{

    [Table("Device")]
    public class Device
    {
         public int Id { get; set; }
        public string Name { get; set; } = "None";
        public string Company { get; set; } = default!;
        public int Price { get; set; }

        public override string ToString()
        {
            return $"{Name} {Company} {Price}";
        }

    }
}