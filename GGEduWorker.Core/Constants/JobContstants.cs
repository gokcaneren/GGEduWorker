namespace GGEduWorker.Core.Constants
{
    public static class JobContstants
    {
        public const string Job = "Job";

        public static class JobWorker
        {
            public const string SlotGenerator = $"{Job}-SlotGenerator";
            public const string BookingChecker = $"{Job}-BookingChecker";
        }
    }
}
