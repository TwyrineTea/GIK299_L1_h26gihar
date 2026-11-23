
class WCT {

// Skapade startpunkt (metod) för programmet
    static void Main (string [] args) {
        
        Console.WriteLine ("Vad är utetemperaturen i celcius?");
        double uteTemp = double.Parse(Console.ReadLine());
        Console.WriteLine ("Vad är vindhastigheten i m/s?");
        double vindHast = double.Parse (Console.ReadLine());
        double vindHastKmh = mpTillKmh (vindHast);
        double vindChill = Calc(uteTemp, vindHastKmh);

        Console.WriteLine("Konverterat blir vindhastigheten i km/h: " + vindHastKmh + "km/h");
        Console.WriteLine("Temperaturen känns som: " + vindChill + " Celcius");
        Console.ReadLine ();
    }

// Formulan:13.12 + 0.6215 * T - 11.37 * V^0.16 + 0.3965 * T * V^0.16
// Metod för ekvationen. Math.Pow istället för ^
    static double Calc (double uteTemp, double vindHast) {

        double vindChill = 13.12 + 0.6215 * uteTemp - 11.37 * Math.Pow (vindHast, 0.16) + 0.3965 * uteTemp * Math.Pow (vindHast, 0.16);
        return vindChill;

    }

// Konvertera m/s till km/h
    static int mpTillKmh(double mps) {

     return (int)(3.6 * mps);

}

// Konvertera km/h till m/s
static int kmhTillMp(double kmph) {

    return (int)(0.277778 * kmph);

}
}