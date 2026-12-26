namespace PrayerTimesTracker
{
    internal class Program
    {
        static string NextPrayer(int Hour)
        {
            if (Hour>23 || Hour < 0) {
                return "error";
            }
            if (Hour >= 0 && Hour < 5)
            {
                return "Fajr";
            }
            else if (Hour >= 5 && Hour < 12)
            {
                return "Dhuhr";
            }
            else if (Hour >= 12 && Hour < 15)
            {
                return "Asr";
            }
            else if (Hour >= 15 && Hour < 18)
            {
                return "Maghrib";
            }
            else if (Hour >= 18 && Hour < 20)
            {
                return "Isha";
            }
            else
            {
                return "Fajr";
            }
        }
        static void Main(string[] args)
        {
            int Hour = DateTime.Now.Hour;
            Console.WriteLine(Hour);
            Console.WriteLine(NextPrayer(Hour)); 
        }
    }
}
