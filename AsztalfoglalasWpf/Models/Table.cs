using System;
using System.Collections.Generic;
using System.Text;

namespace AsztalfoglalasWpf.Models
{
    public class TableModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Seats { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public int? GroupId { get; set; }

    }
}
