using System;
using System.Collections.Generic;
using System.Text;

namespace AsztalfoglalasWpf.Models
{
    public class Map
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<TableModel> Tables { get; set; } = new();

    }
}
