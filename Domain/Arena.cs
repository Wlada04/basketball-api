using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class Arena
    {
        public int Id { get; set; }
        public String Name { get; set; } = String.Empty;
        public String Country { get; set; } = String.Empty;
        public String City { get; set; } = String.Empty;
        public int Capacity { get; set; }
        public List<Game> Games { get; set; } = new();
    }
}
