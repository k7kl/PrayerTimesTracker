namespace PrayerTimesTracker
{
    public class PrayerTimes
    {
        public TimeSpan FajrTime = new TimeSpan(4, 50, 0);
        public TimeSpan DhuhrTime = new TimeSpan(11, 45, 0);
        public TimeSpan AsrTime = new TimeSpan(14, 58, 0);
        public TimeSpan MaghribTime = new TimeSpan(17, 23, 0);
        public TimeSpan IshaTime = new TimeSpan(18, 35, 0);
    }
    internal class Program
    {

        static TimeSpan CalculateTheNextPrayer(String PrayerName)
        {
            PrayerTimes pt = new PrayerTimes();
            DateTime Time = DateTime.Now;
            TimeSpan PrayerTime = new TimeSpan(0,0,0);
            TimeSpan timenow = (new TimeSpan(Time.Hour, Time.Minute, Time.Second));

            if (PrayerName == "Fajr")
            {
                if ( timenow >= pt.IshaTime)
                {
                    PrayerTime = pt.FajrTime + new TimeSpan(24, 0, 0);
                }
                else
                {
                    PrayerTime = pt.FajrTime;
                }
            }
            else if (PrayerName == "Dhuhr")
            {
                PrayerTime = pt.DhuhrTime;
            }
            else if (PrayerName == "Asr")
            {
                PrayerTime = pt.AsrTime;
            }
            else if (PrayerName == "Maghrib")
            {
                PrayerTime = pt.MaghribTime;
            }
            else if (PrayerName == "Isha")
            {
                PrayerTime = pt.IshaTime;
            }
            return (PrayerTime - timenow);
        }
        static string NextPrayer(TimeSpan TimeNow)
        {
            PrayerTimes pt = new PrayerTimes();

            if (TimeNow < pt.FajrTime)
            {
                return "Fajr";
            }
            else if (TimeNow < pt.DhuhrTime)
            {
                return "Dhuhr";
            }
            else if (TimeNow < pt.AsrTime)
            {
                return "Asr";
            }
            else if (TimeNow < pt.MaghribTime)
            {
                return "Maghrib";
            }
            else if (TimeNow < pt.IshaTime)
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

            TimeSpan timeSpan = new TimeSpan(Time.Hour, Time.Minute, Time.Second);
            Console.WriteLine($"Time now is: {timeSpan}");
            Console.WriteLine($"Next prayer is {NextPrayer(timeSpan)}");
            Console.WriteLine("Next Prayer in: " + CalculateTheNextPrayer(NextPrayer(timeSpan)));

        }
    }
}
