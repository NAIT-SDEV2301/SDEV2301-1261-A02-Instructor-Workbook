using System;
using System.Collections.Generic;
using System.Text;

namespace MauiBlazorIntro.Services
{
    public class AuthSessionService
    {
        private const string TokenKey =
            "authToken";

        public bool IsInitialized { get; private set; }

        public bool IsLoggedIn { get; private set; }

        public string? Token { get; private set; }

        public event Action? Changed;

        public async Task InitializeAsync()
        {
            Token =
                await SecureStorage.Default
                    .GetAsync(TokenKey);

            IsLoggedIn =
                !string.IsNullOrWhiteSpace(Token);

            IsInitialized = true;

            Changed?.Invoke();
        }

        public async Task<bool> LoginAsync(
            string username,
            string password)
        {
            if (username != "user2301" ||
                password != "Password2301")
            {
                return false;
            }

            Token =
                Guid.NewGuid().ToString();
/
            await SecureStorage.Default
                .SetAsync(
                    TokenKey,
                    Token);

            IsLoggedIn = true;

            Changed?.Invoke();

            return true;
        }

        public void Logout()
        {
            SecureStorage.Default.Remove(
                TokenKey);

            Token = null;
            IsLoggedIn = false;

            Changed?.Invoke();
        }
    }
}
