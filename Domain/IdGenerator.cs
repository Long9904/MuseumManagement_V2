namespace Domain
{
    public static class IdGenerator
    {
        public static string GenerateUserId()
        {
            return $"u-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..7]}";
        }

        public static string GenerateUserSettingsId()
        {
            return $"us-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..7]}";
        }
    }
}
