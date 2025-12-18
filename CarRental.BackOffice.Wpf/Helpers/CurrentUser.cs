using CarRental.Domain.Entities;

namespace CarRental.BackOffice.Wpf.Helpers
{
    public static class CurrentUser
    {
        public static User User { get; set; }

        public static bool IsAuthenticated => User != null;

        public static bool IsAdmin => User?.Role == Domain.Enums.UserRole.Admin;

        public static string FullName => User != null ? $"{User.FirstName} {User.LastName}" : "";

        public static void Clear()
        {
            User = null;
        }
    }
}
