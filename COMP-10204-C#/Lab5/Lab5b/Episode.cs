using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5b
{
    /// <summary>
    /// I, Churchill Daniel, 000983683 certify that this material is my original work.
    /// No other person's work has been used without due acknowledgement.
    /// </summary>
    internal class Episode
    {
        public string StoryId { get; set; }
        public int Season  { get; set; }
        public int SeasonYear { get; set; }
        public string Title { get; set; }

        public Episode(string storyId, int season, int seasonYear, string title)
        {
            StoryId = storyId;
            Season = season;
            SeasonYear = seasonYear;
            Title = title;
        }
    }
}
