using System.Security.Cryptography;
using System.Text;

namespace ChainMarket.Web.Services
{
    public class AdminAuthenticationService
    {
        private readonly IConfiguration _configuration;

        public AdminAuthenticationService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public bool ValidatePassword(string password)
        {
            var configuredPassword = _configuration["Admin:Password"];

            if (string.IsNullOrWhiteSpace(configuredPassword) || string.IsNullOrWhiteSpace(password))
            {
                return false;
            }

            var enteredHash = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            var configuredHash = SHA256.HashData(Encoding.UTF8.GetBytes(configuredPassword));

            return CryptographicOperations.FixedTimeEquals(enteredHash, configuredHash);
        }
    }
}