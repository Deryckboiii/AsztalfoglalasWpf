using System;
using System.Collections.Generic;
using System.Text;

namespace AsztalfoglalasWpf.Models
{
    public class Reservation
    {
        public int Id { get; set; }
        public int TableId { get; set; }
        public string CustomerName { get; set; }
        public int People { get; set; }
        public DateTime Time { get; set; }

    }
}

