using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace SentinelTestSonar
{
    /// <summary>
    /// SECURE VERSION - Best practices applied, all issues fixed
    /// </summary>
    public class SecureApp
    {
        private readonly string _connectionString;

        public SecureApp(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        /// <summary>
        /// Fetch user by ID using parameterized query (CWE-89 prevention)
        /// </summary>
        public Dictionary<string, object> GetUserById(int userId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (var command = new SqlCommand("SELECT id, username, email, role FROM users WHERE id = @UserId", connection))
                {
                    // Parameterized query prevents SQL injection
                    command.Parameters.AddWithValue("@UserId", userId);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Dictionary<string, object>
                            {
                                { "id", reader["id"] },
                                { "username", reader["username"] },
                                { "email", reader["email"] },
                                { "role", reader["role"] }
                            };
                        }
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// Authenticate user securely using environment variables for credentials
        /// </summary>
        public bool AuthenticateUser(string username, string hashedPassword)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username cannot be empty", nameof(username));

            if (string.IsNullOrWhiteSpace(hashedPassword))
                throw new ArgumentException("Password cannot be empty", nameof(hashedPassword));

            // Retrieve admin password from environment, not hardcoded
            string storedHashedPassword = Environment.GetEnvironmentVariable("APP_ADMIN_PASSWORD_HASH");
            if (string.IsNullOrEmpty(storedHashedPassword))
                throw new InvalidOperationException("Admin password not configured");

            // Use constant-time comparison to prevent timing attacks
            return ConstantTimeEquals(hashedPassword, storedHashedPassword);
        }

        /// <summary>
        /// Helper: Constant-time string comparison to prevent timing attacks
        /// </summary>
        private static bool ConstantTimeEquals(string a, string b)
        {
            if (a.Length != b.Length)
                return false;

            int result = 0;
            for (int i = 0; i < a.Length; i++)
                result |= a[i] ^ b[i];

            return result == 0;
        }

        /// <summary>
        /// Process data safely with proper input validation
        /// </summary>
        public string ProcessDataSafely(string input)
        {
            // Validate and sanitize input
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            // Limit input length to prevent DoS
            const int maxLength = 1000;
            string sanitized = input.Substring(0, Math.Min(input.Length, maxLength));

            // Simple processing - no SQL injection risk
            return $"Processed: {sanitized}";
        }
    }
}
