
using ShoeShopva.models;

namespace ShoeShopva
{
    public static class Session
    {
        public static User CurrentUser { get; set; }

        public static bool IsAuthenticated
        {
            get { return CurrentUser != null; }
        }

        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}
