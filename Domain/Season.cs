using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Domain
{
    public class Season
    {
        public int Id { get; set; }
        public String Period { get; set; } = String.Empty;
        public int LeagueId { get; set; }
        public League League { get; set; }
        public List<Game> Games { get; set; } = new();
        public List<Participation> Participations { get; set; } = new();

    }
}
