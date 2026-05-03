using System;
using System.Collections.Generic;
using System.Text;

namespace targil2_Gaya_Ella_
{
    internal class FighterJet : Aircraft
    {
        bool missilesLoaded;

        public FighterJet(string flightNumber, int altitude, bool missilesLoaded) : base( flightNumber,  altitude)
        { 
            this.missilesLoaded = missilesLoaded;
        
        }

        
        
            public override void PrintStatus()
        {
            Console.WriteLine("flight Number: " + flightNumber);
            Console.WriteLine("Altitude: " + altitude);
            Console.WriteLine("Armed: " + missilesLoaded);
        
        }

        public void FireMissile()
        {

        
            Console.WriteLine("Fired Missile!");
            missilesLoaded = false;
        }
    }
    
}
