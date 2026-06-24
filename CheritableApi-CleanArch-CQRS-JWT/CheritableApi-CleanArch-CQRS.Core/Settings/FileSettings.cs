namespace CheritableApi_CleanArch_CQRS_JWT.Core.Settings
{
    public static class FileSettings
    {
        public const string ImgaesPath = "/images/members";

        public const string AllowedExtensions = ".jpg,.jpeg,.png";

        public const int MaxFileSiezInMB = 1;
        public const int MaxFileSiezInBytes = MaxFileSiezInMB * 1024 * 1024;
    }
}
