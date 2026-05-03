using targil2_Gaya_Ella_;

Console.WriteLine("===== Question 1 - Bank =====");

Account regular = new Account(1, 1000);
VipAccount vip = new VipAccount(2, 1000);

Console.WriteLine("=== Regular Account ===");
regular.Withdraw(500);
regular.Withdraw(600);

Console.WriteLine();

Console.WriteLine("=== VIP Account ===");
vip.Withdraw(500);
vip.Withdraw(6000);
vip.Withdraw(10000);

Console.WriteLine();

Console.WriteLine("=== Polymorphism Test ===");

Account test = new VipAccount(3, 1000);
test.Withdraw(6000);


// שאלה 2
Console.WriteLine();
Console.WriteLine("===== Question 2 - Aircraft =====");

Aircraft[] aircrafts = new Aircraft[4];

aircrafts[0] = new PassengerPlane("AA123", 10000, 150);
aircrafts[1] = new PassengerPlane("BB456", 12000, 200);
aircrafts[2] = new FighterJet("F16", 15000, true);
aircrafts[3] = new FighterJet("F35", 18000, true);

foreach (Aircraft a in aircrafts)
{
    a.PrintStatus();

    if (a is FighterJet)
    {
        FighterJet f = (FighterJet)a;
        f.FireMissile();
    }

    Console.WriteLine("----------");
}

Console.ReadLine();