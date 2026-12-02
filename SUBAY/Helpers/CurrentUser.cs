namespace SUBAY.Helpers
{
    /// <summary>
    /// Remembers who is logged in, so ANY form can ask:
    ///   CurrentUser.FullName, CurrentUser.Role, CurrentUser.IsAdmin ...
    ///
    /// "static" means there is only one copy for the whole app
    /// (you never write "new CurrentUser()").
    /// The values come from the Users table when login succeeds.
    /// </summary>
    public static class CurrentUser
    {
        public static int UserID { get; private set; }
        public static string Username { get; private set; }
        public static string FullName { get; private set; }
        public static string Role { get; private set; }   // "Admin", "Registrar" or "Instructor"

        public static bool IsLoggedIn  { get { return UserID > 0; } }
        public static bool IsAdmin     { get { return Role == "Admin"; } }
        public static bool IsRegistrar { get { return Role == "Registrar"; } }
        public static bool IsInstructor{ get { return Role == "Instructor"; } }

        /// <summary>Called by frmLogin after a successful login.</summary>
        public static void SignIn(int userId, string username, string fullName, string role)
        {
            UserID = userId;
            Username = username;
            FullName = fullName;
            Role = role;
        }

        /// <summary>Called when the user clicks Logout.</summary>
        public static void SignOut()
        {
            UserID = 0;
            Username = null;
            FullName = null;
            Role = null;
        }
    }
}
