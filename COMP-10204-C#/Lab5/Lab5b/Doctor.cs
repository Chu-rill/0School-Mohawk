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
    internal class Doctor
    {
        public int DoctorId { get; set; }
        public string Actor {  get; set; }
        public int Series {  get; set; }
        public int Age { get; set; }
        public string Debut { get; set; }
        public byte[] Picture { get; set; }

        public Doctor(int doctorId, string actor, int series,int age,string debut, byte[] picture)
        {
            DoctorId = doctorId;
            Actor = actor;
            Series = series;
            Age = age;
            Debut = debut;
            Picture = picture;
        }
    }

   
}
