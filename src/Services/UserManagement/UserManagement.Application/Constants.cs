namespace UserManagement.Application;

public static class Constants
{
    public static class PlayerProfile
    {
        public static class NickName
        {
            public const int MinLength = 3;
            public const int MaxLength = 16;
        }

        public static class AvatarUrl
        {
            public const int MaxLength = 512;
        }
    }
}
