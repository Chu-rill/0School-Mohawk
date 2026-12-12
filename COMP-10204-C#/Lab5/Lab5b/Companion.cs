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
    internal class Companion
    {
        public string Name { get; set; }
        public string Actor {  get; set; }
        public int DoctorId { get; set; }
        public string StoryId { get; set; }

        public Companion(string  name, string actor, int doctorId, string storyId)
        {
            Name = name;
            Actor = actor;
            DoctorId = doctorId;
            StoryId = storyId;
        }
    }
}
