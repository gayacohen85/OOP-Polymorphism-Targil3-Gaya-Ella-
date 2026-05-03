using System;
using System.Collections.Generic;
using System.Text;

namespace targil2_Gaya_Ella_
{
    internal class Aircraft
    {
        protected string flightNumber; //מס טיסה
        protected int altitude; //גובה נוכחי

        public Aircraft(string flightNumber, int altitude)
        {

            this.flightNumber = flightNumber;
            this.altitude = altitude;
        }

        public virtual void PrintStatus()
        {
        }
    }
    
}
