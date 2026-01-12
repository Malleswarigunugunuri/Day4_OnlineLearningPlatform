namespace OnlineLearningPlatform
{
    public static class PlatformConfig
    {
        public static string PlatformName { get; set; } = "LearnSmart";
        public static int MaxLoginAttempts { get; set; } = 3;
        public static int TotalUsers { get; private set; } = 0;

        public static void IncrementUser()
        {
            TotalUsers++;
        }
    }
}
