using System;

namespace EventEaseApp.Services
{
    public class UserSessionService
    {
        private string? _userEmail;
        private string? _userName;

        public event Action? OnSessionChanged;

        public string? UserEmail
        {
            get => _userEmail;
            private set
            {
                if (_userEmail != value)
                {
                    _userEmail = value;
                    OnSessionChanged?.Invoke();
                }
            }
        }

        public string? UserName
        {
            get => _userName;
            private set
            {
                if (_userName != value)
                {
                    _userName = value;
                    OnSessionChanged?.Invoke();
                }
            }
        }

        public bool IsLoggedIn => !string.IsNullOrEmpty(UserEmail);

        public void SetUser(string userName, string userEmail)
        {
            UserName = userName;
            UserEmail = userEmail;
        }

        public void ClearUser()
        {
            UserName = null;
            UserEmail = null;
        }

        public string GetDisplayName()
        {
            return UserName ?? "Guest";
        }
    }
}
