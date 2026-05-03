using System;
using System.Collections.Generic;
using System.Text;

namespace targil2_Gaya_Ella_
{
    internal class PassengerPlane : Aircraft
    {
        private int passengersCount;

        public PassengerPlane(string flightNumber, int altitude,int passengersCount) : base (flightNumber,altitude)
        {
            this.passengersCount = passengersCount;
        }

        public override void PrintStatus()
        {
            Console.WriteLine($"flight Number: {flightNumber}\n Altitude: {altitude}\n Passenger Count: {passengersCount}");
        }
    }
}
