using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace CarWashSystem.Models
{

    public class Inventory
    {

        public int Id { get; set; }

        public string ItemName { get; set; }

        public int Quantity { get; set; }

        public int ReorderLevel { get; set; }

    }

}
