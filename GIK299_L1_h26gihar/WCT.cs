
class WCT {

// Skapade startpunkt (metod) för programmet
    static void Main (string [] args) {

        // Loopa programmet så länge användaren inte väljer att avsluta programmet
        bool runProgrammet = true;
        while (runProgrammet)
        {
            visaMeny();
            int urval;

            // Loopa tills användaren skriver ett giltligt accepterat format
            while (!int.TryParse(Console.ReadLine(), out urval))
            {Console.WriteLine ("Ej giltigt alternativ. Försök igen!");}

            // La till en switch, om värdet gör alternativ 1, kör programmet. Alternativ 2, avsluta.
            switch (urval)
            {
                case 1: 
                runProgrammet = true;
                Console.WriteLine ("Nu startar programmet!");
                exekvera ();
                break;
                case 2:
                runProgrammet = false;
                Console.WriteLine("Nu stänger programmet!");
                break;
                default:
                Console.WriteLine ("Ej valbart alternativ. Försök igen?");
                break;
            }
        }
    }

// Formulan:13.12 + 0.6215 * T - 11.37 * V^0.16 + 0.3965 * T * V^0.16
// Metod för ekvationen. Math.Pow istället för ^
    static double Calc (double uteTemp, double vindHast) {

        double vindChill = 13.12 + 0.6215 * uteTemp - 11.37 * Math.Pow (vindHast, 0.16) + 0.3965 * uteTemp * Math.Pow (vindHast, 0.16);
        return vindChill;

    }

// Konvertera m/s till km/h
    static double mpTillKmh(double mps) {

     return (double)(3.6 * mps);

}

// Metod för menyn, printa välkomstmeddelande och alternativ att räkna köldeffekten eller att avsluta programmet
static void visaMeny ()
    {
        Console.WriteLine ("Välkommen till denna köldeffekt kalkylator!");
        Console.WriteLine ("Vänligen välj en av dessa två menyalternativ");
        Console.WriteLine ("1. Räkna köldeffekten");
        Console.WriteLine ("2. Avsluta programmet");
    }


// Metod för att koppla loopen till programmet
static void exekvera () {

            double uteTemp,vindHast;

                // Ber användaren om input data för att räkna ut köldeffekten
            Console.WriteLine ("Vad är utetemperaturen i celsius?");
            while (!double.TryParse(Console.ReadLine(),out uteTemp))
            {Console.WriteLine ("Ej giltlig formatering. Försök igen!");}

            Console.WriteLine ("Vad är vindhastigheten ?");
            while (!double.TryParse(Console.ReadLine(),out vindHast))
            {Console.WriteLine ("Ej giltlig formatering. Försök igen!");}

            // Kollar att användaren skrivit en giltlig enhet
            Console.WriteLine ("Är det m/s eller km/h?");
            bool testFormat = true;
            string vindTyp = "";
            while (testFormat)
            {
                vindTyp = Console.ReadLine ();
                if (vindTyp == "m/s" || vindTyp == "km/h")
            {
                testFormat = false;
            }
                else
            {
                Console.WriteLine ("Ej giltlig formatering. Försök igen!");
            }
            }

            // Om användaren har skrivit vindhastigheten som m/s, konvertera till km/h
            if (vindTyp == "m/s")
            {
                vindHast = mpTillKmh(vindHast);
            }

            // Utför uträkningen
            double vindChill = Calc(uteTemp, vindHast);

            // Skriver ut resultatet + korta ner utskrivet svar till en decimal
            Console.WriteLine("Konverterat blir vindhastigheten i km/h: " + vindHast + "km/h");
            Console.WriteLine("Temperaturen känns som: " + vindChill.ToString("F1") + " Celcius");

            // Visar siffran på en generell skala hur kallt det är
            if (vindChill > -25)
            {Console.WriteLine ("Det är kallt!");}

            else if (vindChill >= -35 && vindChill <= -25)
            {Console.WriteLine ("Det är väldigt kallt!");}

            else if (vindChill >= -60 && vindChill < -35)
            {Console.WriteLine ("Risk för förfrysning!");}

            else
            {Console.WriteLine ("Hög risk för förfrysning!");}

            Console.ReadLine ();
}
}