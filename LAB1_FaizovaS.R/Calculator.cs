using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB1_FaizovaS.R
{
    public class Calculator
    {
        private int hours;
        private int minutes;
        private int seconds;

        public int Hours { get; set; }
        public int Minutes { get; set; }
        public int Seconds { get; set; }

        public Calculator(int hours, int minutes, int seconds)
        {
            Hours = hours;
            Minutes = minutes;
            Seconds = seconds;
        }

        public int CalculateMinutesToMidnight()
        {
            TimeSpan currentTime = new TimeSpan(Hours, Minutes, Seconds);
            TimeSpan midnight = TimeSpan.FromHours(24);
            TimeSpan timeToMidnight = midnight - currentTime;
            return (int)timeToMidnight.TotalMinutes;
        }

        public string AddMinutes(int minutesToAdd)
        {
            TimeSpan currentTime = new TimeSpan(Hours, Minutes, Seconds);
            TimeSpan newTime = currentTime.Add(TimeSpan.FromMinutes(minutesToAdd));

            if (newTime >= TimeSpan.FromDays(1))
            {
                newTime = newTime - TimeSpan.FromDays(1);
            }

            return newTime.ToString(@"hh\:mm\:ss");
        }
    }
}
