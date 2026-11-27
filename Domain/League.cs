using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class League
    {
        public int Id { get; set; }
        public String Name { get; set; } = String.Empty;
        public String Country { get; set; } = String.Empty;
        public int NumberOfClubs { get; set; }
        public List<Season> Seasons { get; set; } = new();
    }
}
