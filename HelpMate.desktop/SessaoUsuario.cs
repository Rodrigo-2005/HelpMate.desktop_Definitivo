using System;

namespace HelpMate.desktop
{
    
    public static class SessaoUsuario
    {
        public static string CurrentUserId { get; private set; }
        public static string CurrentUserName { get; private set; }
        public static string CurrentUserRole { get; private set; }

        public static void SetSession(string userId, string userName, string role)
        {
            CurrentUserId = userId;
            CurrentUserName = userName;
            CurrentUserRole = role;
        }

        public static void ClearSession()
        {
            CurrentUserId = null;
            CurrentUserName = null;
            CurrentUserRole = null;
        }
    }
}
