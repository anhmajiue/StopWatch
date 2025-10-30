namespace StopWacth
{
    internal class Program
    {
        static void Main()

        {
            Console.WriteLine("This is a simple stopwatch program.");
            Console.WriteLine("Press any key to start the stopwatch...");
            Console.ReadKey();
            Console.WriteLine(DateTime.Now);
            var stopWatch = new StopWatch();
            stopWatch.Start();
            Console.WriteLine("Press any key to stop the stopwatch...");
            Console.ReadKey();
            Console.WriteLine(DateTime.Now);
            stopWatch.Stop();
            Console.WriteLine($"Elapsed time: {stopWatch.GetElapsedTime().TotalMilliseconds} milliseconds");
        }
        
    }
    public class StopWatch
    {
        private DateTime startTime;
        private DateTime endTime;
        public void Start()
        {
            startTime = DateTime.Now;
        }
        public void Stop()
        {
            endTime = DateTime.Now;
        }
        public  TimeSpan GetElapsedTime()
        {
            return endTime - startTime;
        }
    }
}
