
class WCT {

// Skapade startpunkt (metod) för programmet
    static void Main (string [] args) {
        
        Console.WriteLine ("Vad är utetemperaturen?");
        double uteTemp = double.Parse(Console.ReadLine());
        Console.WriteLine ("Vad är vindhastigheten?");
        double vindHast = double.Parse (Console.ReadLine());
        double vindChill = Calc(uteTemp, vindHast);

        Console.WriteLine(vindChill);
        Console.ReadLine ();
    }

// Formulan:13.12 + 0.6215 * T - 11.37 * V^0.16 + 0.3965 * T * V^0.16
// Math.Pow istället för ^
// Skapade metod för ekvationen
    static double Calc (double uteTemp, double vindHast) {

        double vindChill = 13.12 + 0.6215 * uteTemp - 11.37 * Math.Pow (vindHast, 0.16) + 0.3965 * uteTemp * Math.Pow (vindHast, 0.16);
        return vindChill;

    }
}