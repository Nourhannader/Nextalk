using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using chatbot.Core.Interfaces.Services;
using Microsoft.Extensions.Configuration;

namespace chatbot.Ef.Services
{
    public sealed class TokenHashService : ITokenHashService
    {
        private readonly byte[] _key;
        public TokenHashService(IConfiguration configuration)
        {
            var secret = configuration["TokenHashing:Secret"];

            if (string.IsNullOrWhiteSpace(secret))
                throw new InvalidOperationException(
                    "Token hashing secret is not configured.");

            _key = Encoding.UTF8.GetBytes(secret);
        }

        public string Hash(string token)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(token);

            using var hmac = new HMACSHA256(_key);

            var bytes = Encoding.UTF8.GetBytes(token);
            var hash = hmac.ComputeHash(bytes);

            return Convert.ToBase64String(hash);
        }

        public bool Verify(string token, string hash)
        {
            if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(hash))
                return false;

            try
            {
                var expectedHash = Convert.FromBase64String(hash);
                var actualHash = Convert.FromBase64String(Hash(token));

                return CryptographicOperations.FixedTimeEquals( actualHash, expectedHash);
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
