namespace PrayerTimesTracker
{
    internal class Program
    {
        static string NextPrayer(TimeSpan TimeNow)
        {
            TimeSpan FajrTime = new TimeSpan(4,50,0);
            TimeSpan DhuhrTime = new TimeSpan(11, 45, 0);
            TimeSpan AsrTime = new TimeSpan(14, 58, 0);
            TimeSpan MaghribTime = new TimeSpan(17, 23, 0);
            TimeSpan IshaTime = new TimeSpan(18, 35, 0);
            
            if (TimeNow < FajrTime)
            {
                return "Fajr";
            }
            else if (TimeNow < DhuhrTime)    
            {
                return "Dhuhr";
            }
            else if (TimeNow < AsrTime)
            {
                return "Asr";
            }
            else if (TimeNow < MaghribTime)
            {
                return "Maghrib";
            }
            else if (TimeNow < IshaTime)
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
            DateTime Time = DateTime.Now;

            TimeSpan timeSpan = new TimeSpan(Time.Hour,Time.Minute,Time.Second);
            Console.WriteLine($"Time now is: {timeSpan}");
            Console.WriteLine($"Next prayer is {NextPrayer(timeSpan)}"); 
        }
    }
}
