using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class Participation
    {
        public int SeasonId { get; set; }
        public Season Season { get; set; }
        public int ClubId { get; set; }
        public Club Club { get; set; }
        public int Wins { get; set; }
        public int Losses { get; set; }

    }
}
