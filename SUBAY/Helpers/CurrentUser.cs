namespace SUBAY.Helpers
{
    public static class CurrentUser
    {
        public static int UserID { get; private set; }
        public static string Username { get; private set; }
        public static string FullName { get; private set; }
        public static string Role { get; private set; }
        public static int? InstructorID { get; private set; }
        public static int? StudentID { get; private set; }

        public static bool IsLoggedIn  { get { return UserID > 0; } }
        public static bool IsAdmin     { get { return Role == "Admin"; } }
        public static bool IsRegistrar { get { return Role == "Registrar"; } }
        public static bool IsInstructor{ get { return Role == "Instructor"; } }
        public static bool IsStudent   { get { return Role == "Student"; } }

        public static void SignIn(int userId, string username, string fullName, string role, int? instructorId = null, int? studentId = null)
        {
            UserID = userId;
            Username = username;
            FullName = fullName;
            Role = role;
            InstructorID = instructorId;
            StudentID = studentId;
        }

        public static void SignOut()
        {
            UserID = 0;
            Username = null;
            FullName = null;
            Role = null;
            InstructorID = null;
            StudentID = null;
        }
    }
}
